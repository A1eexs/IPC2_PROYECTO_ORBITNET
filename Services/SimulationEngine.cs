using OrbitNet_NetCore.Data;
using OrbitNet_NetCore.Models;
using OrbitNet_NetCore.Structures.Buffer;
using OrbitNet_NetCore.Structures.OrthogonalMatrix;
using System.Threading;

namespace OrbitNet_NetCore.Services;

public class SimulationEngine : ISimulationEngine
{
    private readonly OrbitNetMemoryStore memoryStore;
    private readonly TransmitterReceiver transmitterReceiver;
    private readonly SemaphoreSlim simulationLock = new(1, 1);

    public SimulationEngine(OrbitNetMemoryStore memoryStore, TransmitterReceiver transmitterReceiver)
    {
        this.memoryStore = memoryStore;
        this.transmitterReceiver = transmitterReceiver;
    }

    public async Task<SimulationStepResult> AdvanceAsync(int ticks)
    {
        if (ticks <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(ticks), "El numero de ticks debe ser mayor a 0.");
        }

        await simulationLock.WaitAsync();

        try
        {
            int eventsProcessed = 0;

            for (int tick = 0; tick < ticks; tick++)
            {
                memoryStore.CurrentTick++;

                MatrixNode? satelliteNode = FindSatelliteWithHighestPriorityMessage();

                if (satelliteNode == null)
                {
                    continue;
                }

                AbbNode? message = satelliteNode.Buffer.Dequeue();

                if (message == null)
                {
                    continue;
                }

                eventsProcessed++;
                await ProcessMessageAsync(satelliteNode, message);
            }

            SimulationStepResult result = new SimulationStepResult
            {
                CurrentTick = memoryStore.CurrentTick,
                EventsProcessed = eventsProcessed,
                Details = $"Simulación avanzada correctamente. Se procesaron {eventsProcessed} mensajes."
            };

            memoryStore.LastSimulationResult = result;
            memoryStore.LogAudit.WriteEvent(
                "INFO",
                $"Simulación por ticks ejecutada. Tick actual: {memoryStore.CurrentTick}. Mensajes procesados: {eventsProcessed}."
            );

            return result;
        }
        finally
        {
            simulationLock.Release();
        }
    }

    private MatrixNode? FindSatelliteWithHighestPriorityMessage()
    {
        MatrixNode? selectedNode = null;
        AbbNode? selectedMessage = null;
        HeaderNode? rowHeader = memoryStore.Matrix.GetRowHeaders();

        while (rowHeader != null)
        {
            MatrixNode? current = rowHeader.Access;

            while (current != null)
            {
                if (current.NodeType == "SATELLITE" && !current.Buffer.IsEmpty())
                {
                    AbbNode? candidate = current.Buffer.Peek();

                    if (candidate != null &&
                        (selectedMessage == null || candidate.Priority > selectedMessage.Priority))
                    {
                        selectedNode = current;
                        selectedMessage = candidate;
                    }
                }

                current = current.Right;
            }

            rowHeader = rowHeader.Next;
        }

        return selectedNode;
    }

    private async Task ProcessMessageAsync(MatrixNode satelliteNode, AbbNode message)
    {
        MatrixNode? localDestination = memoryStore.Matrix.SearchAntennaByIp(message.DestIp);

        if (localDestination != null)
        {
            memoryStore.LastRelayTrace = new RelayTrace
            {
                MessageId = message.HexCode,
                EmitterId = satelliteNode.Id,
                DestinationIp = message.DestIp,
                DestinationNode = localDestination.Id,
                Relayed = false,
                HopCount = CalculateLocalHopCount(satelliteNode, localDestination)
            };

            memoryStore.LastRelayTraceText =
                $"{satelliteNode.Id} -> {localDestination.Id} ({message.DestIp}) | ENTREGADO_LOCALMENTE | Tick {memoryStore.CurrentTick}";

            memoryStore.LogAudit.WriteEvent(
                "INFO",
                $"Tick {memoryStore.CurrentTick}: mensaje {message.HexCode} entregado localmente desde {satelliteNode.Id} hacia {localDestination.Id}."
            );

            return;
        }

        RelayMessageDto relayDto = new RelayMessageDto
        {
            CodigoHex = message.HexCode,
            EmisorId = message.EmisorId,
            DestinoIp = message.DestIp,
            Prioridad = message.Priority,
            Contenido = message.Content
        };

        RelayDispatchStatus relayStatus = await transmitterReceiver.SendToSiblingInstanceAsync(relayDto);

        if (relayStatus == RelayDispatchStatus.AcceptedBySibling)
        {
            memoryStore.LastRelayTraceText =
                $"{satelliteNode.Id} -> INSTANCIA_HERMANA ({message.DestIp}) | RETRANSMITIDO | Tick {memoryStore.CurrentTick}";

            memoryStore.LogAudit.WriteEvent(
                "INFO",
                $"Tick {memoryStore.CurrentTick}: mensaje {message.HexCode} retransmitido desde {satelliteNode.Id} hacia la instancia hermana para la IP {message.DestIp}."
            );

            return;
        }

        if (relayStatus == RelayDispatchStatus.DestinationMissingEverywhere)
        {
            memoryStore.LastRelayTraceText =
                $"{satelliteNode.Id} -> INSTANCIA_HERMANA ({message.DestIp}) | DESTINO_NO_EXISTE | Tick {memoryStore.CurrentTick}";

            memoryStore.LogAudit.WriteEvent(
                "ERROR",
                $"Tick {memoryStore.CurrentTick}: el mensaje {message.HexCode} fue descartado porque la IP {message.DestIp} no existe ni localmente ni en la instancia hermana."
            );

            return;
        }

        satelliteNode.Buffer.Enqueue(message);

        memoryStore.LastRelayTraceText =
            $"{satelliteNode.Id} -> INSTANCIA_HERMANA ({message.DestIp}) | RETRANSMISION_FALLIDA | Tick {memoryStore.CurrentTick}";

        memoryStore.LogAudit.WriteEvent(
            "ERROR",
            $"Tick {memoryStore.CurrentTick}: falló la retransmisión del mensaje {message.HexCode} hacia la instancia hermana para la IP {message.DestIp}."
        );
    }

    private static int CalculateLocalHopCount(MatrixNode source, MatrixNode destination)
    {
        int hops = 0;

        if (source.Row != destination.Row)
        {
            hops++;
        }

        if (source.Col != destination.Col)
        {
            hops++;
        }

        return hops + 1;
    }
}
