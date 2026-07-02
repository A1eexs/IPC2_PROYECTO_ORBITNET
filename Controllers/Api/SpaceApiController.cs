using Microsoft.AspNetCore.Mvc;
using OrbitNet_NetCore.Data;
using OrbitNet_NetCore.Models;
using OrbitNet_NetCore.Services;
using OrbitNet_NetCore.Structures.Buffer;
using OrbitNet_NetCore.Structures.OrthogonalMatrix;
using System.Text;

namespace OrbitNet_NetCore.Controllers.Api;

[ApiController]
[Route("api/v1/space")]
public class SpaceApiController : ControllerBase
{
    private readonly OrbitNetMemoryStore memoryStore;
    private readonly IXmlIngestionService xmlService;
    private readonly TransmitterReceiver transmitterReceiver;
    private readonly IConfiguration configuration;
    private readonly ISimulationEngine simulationEngine;

    public SpaceApiController(
        OrbitNetMemoryStore memoryStore,
        IXmlIngestionService xmlService,
        TransmitterReceiver transmitterReceiver,
        IConfiguration configuration,
        ISimulationEngine simulationEngine)
    {
        this.memoryStore = memoryStore;
        this.xmlService = xmlService;
        this.transmitterReceiver = transmitterReceiver;
        this.configuration = configuration;
        this.simulationEngine = simulationEngine;
    }

    [HttpPost("config")]
    public IActionResult LoadConfig([FromBody] XmlConfigRequest request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.XmlData))
        {
            return BadRequest(new
            {
                status = "Error",
                error_code = "EMPTY_PAYLOAD",
                details = "El campo xml_data no puede estar vacÃ­o."
            });
        }

        XmlLoadResult result = xmlService.ProcessXml(request.XmlData);

        if (!result.Success)
        {
            return BadRequest(new
            {
                status = "Error",
                error_code = "XML_SCHEMA_VIOLATION",
                details = result.Message
            });
        }

        return Ok(new
        {
            status = "Success",
            message = result.Message,
            timestamp = DateTime.UtcNow.ToString("o")
        });
    }

    [HttpPost("relay")]
    public async Task<IActionResult> Relay([FromBody] RelayRequest request)
    {
        string authHeader = Request.Headers["Authorization"].ToString();

        if (!ValidateBasicAuth(authHeader))
        {
            memoryStore.LogAudit.WriteEvent(
                "ERROR",
                "Intento de acceso no autorizado. Cabecera HTTP Basic Auth invÃ¡lida o ausente."
            );
            return Unauthorized(new
            {
                status = "Unauthorized",
                details = "Acceso restringido. Cabecera HTTP Basic Auth invÃ¡lida o ausente."
            });
        }

        if (request == null)
        {
            memoryStore.LogAudit.WriteEvent(
                "ERROR",
                "Se recibió un payload nulo en el endpoint de reenvío de mensajes."
            );
            return BadRequest(new
            {
                status = "Error",
                details = "Payload inválido."
            });
        }

        if (string.IsNullOrWhiteSpace(request.CodigoHex) ||
            string.IsNullOrWhiteSpace(request.EmisorId) ||
            string.IsNullOrWhiteSpace(request.DestinoIp) ||
            string.IsNullOrWhiteSpace(request.Contenido))
        {
            memoryStore.LogAudit.WriteEvent(
                "ERROR",
                "Todos los campos del mensaje son obligatorios."
            );
            return BadRequest(new
            {
                status = "Error",
                details = "Todos los campos del mensaje son obligatorios."
            });
        }

        if (request.Prioridad < 1 || request.Prioridad > 5)
        {
            memoryStore.LogAudit.WriteEvent(
                "ERROR",
                "La prioridad del mensaje está fuera del rango válido (1-5)."
            );
            return BadRequest(new
            {
                status = "Error",
                details = "La prioridad debe estar entre 1 y 5."
            });
        }

        bool yaFueEnviado = Request.Headers["X-OrbitNet-Forwarded"].ToString() == "true";
        MatrixNode? receptor = memoryStore.Matrix.SearchAntennaByIp(request.DestinoIp);

        if (receptor != null)
        {
            if (yaFueEnviado)
            {
                return QueueForwardedMessage(request, receptor);
            }

            return DeliverLocally(request, receptor);
        }

        if (yaFueEnviado)
        {
            memoryStore.LogAudit.WriteEvent(
                "ERROR",
                $"La IP destino {request.DestinoIp} no existe ni en esta instancia ni en la instancia hermana. Mensaje {request.CodigoHex} descartado."
            );
            return NotFound(new
            {
                status = "Error",
                details = "No fue posible entregar el mensaje. La IP destino no existe en ninguna de las dos instancias de OrbitNet."
            });
        }

        RelayMessageDto relayDto = new RelayMessageDto
        {
            CodigoHex = request.CodigoHex,
            EmisorId = request.EmisorId,
            DestinoIp = request.DestinoIp,
            Prioridad = request.Prioridad,
            Contenido = request.Contenido
        };

        RelayDispatchStatus relayStatus = await transmitterReceiver.SendToSiblingInstanceAsync(relayDto);

        if (relayStatus == RelayDispatchStatus.DestinationMissingEverywhere)
        {
            memoryStore.LogAudit.WriteEvent(
                "ERROR",
                $"La IP destino {request.DestinoIp} no existe ni en esta instancia ni en la instancia hermana. Mensaje {request.CodigoHex} descartado."
            );

            return NotFound(new
            {
                status = "Error",
                details = "No fue posible entregar el mensaje. La IP destino no existe en ninguna de las dos instancias de OrbitNet."
            });
        }

        if (relayStatus == RelayDispatchStatus.CommunicationFailure)
        {
            memoryStore.LogAudit.WriteEvent(
                "ERROR",
                $"No fue posible comunicarse con la instancia hermana para buscar la IP {request.DestinoIp}. Mensaje {request.CodigoHex}."
            );

            return StatusCode(500, new
            {
                status = "Error",
                details = "La IP no existe en esta instancia y no fue posible comunicarse con la instancia hermana. Verifique que el otro servidor esté en ejecución."
            });
        }

        memoryStore.LogAudit.WriteEvent(
            "INFO",
            $"La IP {request.DestinoIp} no existe en esta instancia. El mensaje {request.CodigoHex} fue reenviado a la instancia hermana."
        );

        return Ok(new
        {
            status = "Forwarded",
            message = "La IP destino no pertenece a esta instancia. El mensaje fue reenviado correctamente a la instancia hermana para continuar la bÃºsqueda.",
            destino_ip = request.DestinoIp
        });
    }

    [HttpPost("simulation/step")]
    public async Task<IActionResult> SimulationStep([FromBody] SimulationStepRequest request)
    {
        if (request == null || request.Ticks <= 0)
        {
            return BadRequest(new
            {
                status = "Error",
                details = "El nÃºmero de ticks debe ser mayor a 0."
            });
        }

        return Ok(await simulationEngine.AdvanceAsync(request.Ticks));
    }

    private IActionResult DeliverLocally(RelayRequest request, MatrixNode receptor)
    {
        AbbNode paquete = new AbbNode(
            request.CodigoHex,
            request.EmisorId,
            request.DestinoIp,
            request.Prioridad,
            request.Contenido
        );

        MatrixNode? sateliteEmisor = memoryStore.Matrix.SearchSatelliteById(request.EmisorId);

        if (sateliteEmisor != null)
        {
            sateliteEmisor.Buffer.Enqueue(paquete);
        }

        double ocupacion = receptor.Buffer.Count / 10.0 * 100;
        int saltos = 0;

        if (sateliteEmisor != null)
        {
            saltos = CalculateHopCount(sateliteEmisor, receptor);
        }

        memoryStore.LogAudit.WriteEvent(
            "INFO",
            $"Mensaje {request.CodigoHex} entregado localmente. La IP {request.DestinoIp} pertenece a {receptor.Id}. Ocupación del buffer: {ocupacion}%."
        );

        memoryStore.LastRelayTrace = new RelayTrace
        {
            MessageId = request.CodigoHex,
            EmitterId = request.EmisorId,
            DestinationIp = request.DestinoIp,
            DestinationNode = receptor.Id,
            Relayed = false,
            HopCount = saltos
        };

        return StatusCode(201, new
        {
            status = "Routed",
            message = $"Destino encontrado en esta instancia. El mensaje fue entregado correctamente al nodo {receptor.Id}.",
            queue_occupancy_percentage = ocupacion
        });
    }

    private IActionResult QueueForwardedMessage(RelayRequest request, MatrixNode receptor)
    {
        MatrixNode? sateliteRelay = FindRelaySatelliteForAntenna(receptor, request.EmisorId);

        if (sateliteRelay == null)
        {
            memoryStore.LogAudit.WriteEvent(
                "ERROR",
                $"No se encontró un satélite local para encolar el mensaje {request.CodigoHex} dirigido a {receptor.Id}."
            );

            return StatusCode(500, new
            {
                status = "Error",
                details = "La instancia receptora no encontró un satélite local para recibir el mensaje reenviado."
            });
        }

        AbbNode paquete = new AbbNode(
            request.CodigoHex,
            request.EmisorId,
            request.DestinoIp,
            request.Prioridad,
            request.Contenido
        );

        sateliteRelay.Buffer.Enqueue(paquete);

        double ocupacionRelay = sateliteRelay.Buffer.Count / 10.0 * 100;

        memoryStore.LogAudit.WriteEvent(
            "INFO",
            $"Mensaje {request.CodigoHex} recibido desde la instancia hermana. Se encoló en {sateliteRelay.Id} para entrega hacia {receptor.Id}. Ocupación del buffer: {ocupacionRelay}%."
        );

        memoryStore.LastRelayTrace = new RelayTrace
        {
            MessageId = request.CodigoHex,
            EmitterId = sateliteRelay.Id,
            DestinationIp = request.DestinoIp,
            DestinationNode = receptor.Id,
            Relayed = true,
            HopCount = CalculateHopCount(sateliteRelay, receptor)
        };

        return StatusCode(201, new
        {
            status = "Queued",
            message = $"Destino encontrado en esta instancia. El mensaje fue encolado en {sateliteRelay.Id} para su entrega local al nodo {receptor.Id}.",
            queue_occupancy_percentage = ocupacionRelay
        });
    }

    private bool ValidateBasicAuth(string authHeader)
    {
        if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Basic "))
        {
            return false;
        }

        try
        {
            string base64 = authHeader.Substring("Basic ".Length).Trim();
            string decoded = Encoding.UTF8.GetString(Convert.FromBase64String(base64));
            return decoded == "orbitnet_admin:USAC_ECYS_2026";
        }
        catch
        {
            return false;
        }
    }

    private MatrixNode? FindRelaySatelliteForAntenna(MatrixNode receptor, string originalEmitterId)
    {
        MatrixNode? sateliteLocal = memoryStore.Matrix.SearchSatelliteById(originalEmitterId);

        if (sateliteLocal != null)
        {
            return sateliteLocal;
        }

        MatrixNode? bestSatellite = null;
        int bestDistance = int.MaxValue;
        HeaderNode? rowHeader = memoryStore.Matrix.GetRowHeaders();

        while (rowHeader != null)
        {
            MatrixNode? current = rowHeader.Access;

            while (current != null)
            {
                if (current.NodeType == "SATELLITE")
                {
                    int distance = Math.Abs(current.Row - receptor.Row) + Math.Abs(current.Col - receptor.Col);

                    if (distance < bestDistance)
                    {
                        bestDistance = distance;
                        bestSatellite = current;
                    }
                }

                current = current.Right;
            }

            rowHeader = rowHeader.Next;
        }

        return bestSatellite;
    }

    private static int CalculateHopCount(MatrixNode origen, MatrixNode receptor)
    {
        int saltos = 0;

        if (origen.Row != receptor.Row)
        {
            saltos++;
        }

        if (origen.Col != receptor.Col)
        {
            saltos++;
        }

        return saltos + 1;
    }
}

public class XmlConfigRequest
{
    [System.Text.Json.Serialization.JsonPropertyName("xml_data")]
    public string XmlData { get; set; } = string.Empty;
}

public class RelayRequest
{
    public string CodigoHex { get; set; } = string.Empty;
    public string EmisorId { get; set; } = string.Empty;
    public string DestinoIp { get; set; } = string.Empty;
    public int Prioridad { get; set; }
    public string Contenido { get; set; } = string.Empty;
}

public class AntennaDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string IpAddress { get; set; } = string.Empty;
    public string Instance { get; set; } = string.Empty;
}

public class SimulationStepRequest
{
    public int Ticks { get; set; }
}
