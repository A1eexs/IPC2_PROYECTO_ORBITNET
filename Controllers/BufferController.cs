using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using OrbitNet_NetCore.Data;
using OrbitNet_NetCore.Structures.Buffer;
using OrbitNet_NetCore.Structures.OrthogonalMatrix;
using OrbitNet_NetCore.Validators;
using System.Text.RegularExpressions;
using LocalizedResource = OrbitNet_NetCore.Internacionalizacion.Internacionalizacion;

namespace OrbitNet_NetCore.Controllers;

public class BufferController : Controller
{
    private readonly OrbitNetMemoryStore memoryStore;
    private readonly OrbitNetRegexValidator validator;
    private readonly IStringLocalizer<LocalizedResource> localizer;

    public BufferController(
        OrbitNetMemoryStore memoryStore,
        IStringLocalizer<LocalizedResource> localizer)
    {
        this.memoryStore = memoryStore;
        this.localizer = localizer;
        validator = new OrbitNetRegexValidator();
    }

    [HttpGet]
    public IActionResult Index()
    {
        LoadViewData();
        ViewBag.Success = TempData["SuccessMessage"];
        ViewBag.Error = TempData["ErrorMessage"];
        ViewBag.DequeuedHex = TempData["DequeuedHex"];
        ViewBag.DequeuedPriority = TempData["DequeuedPriority"];
        ViewBag.DequeuedDestIp = TempData["DequeuedDestIp"];
        ViewBag.HexCode = GenerateHexCode();
        return View();
    }

    [HttpPost]
    public IActionResult Enqueue(
        string hexCode,
        string emisorId,
        string destIp,
        int priority,
        string content)
    {
        LoadViewData();

        ViewBag.HexCode = hexCode;
        ViewBag.EmisorId = emisorId;
        ViewBag.DestIp = destIp;
        ViewBag.Priority = priority;
        ViewBag.Content = content;

        if (string.IsNullOrWhiteSpace(hexCode))
        {
            ViewBag.Error = localizer["Buf_ErrorHexEmpty"].Value;
            ViewBag.HexCode = GenerateHexCode();
            return View("Index");
        }

        if (string.IsNullOrWhiteSpace(emisorId))
        {
            ViewBag.Error = localizer["Buf_ErrorEmitterEmpty"].Value;
            ViewBag.HexCode = GenerateHexCode();
            return View("Index");
        }

        if (string.IsNullOrWhiteSpace(destIp))
        {
            ViewBag.Error = localizer["Buf_ErrorDestEmpty"].Value;
            ViewBag.HexCode = GenerateHexCode();
            return View("Index");
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            ViewBag.Error = localizer["Buf_ErrorContentEmpty"].Value;
            ViewBag.HexCode = GenerateHexCode();
            return View("Index");
        }

        if (!Regex.IsMatch(hexCode, @"^[0-9A-Fa-f]{4}$"))
        {
            ViewBag.Error = localizer["Buf_ErrorHexInvalid"].Value;
            ViewBag.HexCode = GenerateHexCode();
            return View("Index");
        }

        bool emisorEcuatorial = validator.EsIdEcuatorialValido(emisorId);
        bool emisorPolar = validator.EsIdPolarValido(emisorId);

        if (!emisorEcuatorial && !emisorPolar)
        {
            ViewBag.Error = localizer["Buf_ErrorEmitterInvalid", emisorId].Value;
            ViewBag.HexCode = GenerateHexCode();
            return View("Index");
        }

        if (!validator.EsIpValida(destIp))
        {
            ViewBag.Error = localizer["Buf_ErrorDestInvalid", destIp].Value;
            ViewBag.HexCode = GenerateHexCode();
            return View("Index");
        }

        MatrixNode? localIpNode = memoryStore.Matrix.SearchByIp(destIp);

        if (localIpNode != null && localIpNode.NodeType != "ANTENNA")
        {
            ViewBag.Error = localizer["Buf_ErrorDestNotAntenna", destIp].Value;
            ViewBag.HexCode = GenerateHexCode();
            return View("Index");
        }

        if (priority < 1 || priority > 5)
        {
            ViewBag.Error = localizer["Buf_ErrorPriorityRange"].Value;
            ViewBag.HexCode = GenerateHexCode();
            return View("Index");
        }

        if (!HayNodos())
        {
            ViewBag.Error = localizer["Buf_ErrorNoSatellites"].Value;
            ViewBag.HexCode = GenerateHexCode();
            return View("Index");
        }

        if (HexCodeExistsInMatrix(hexCode))
        {
            ViewBag.Error = localizer["Buf_ErrorHexExists", hexCode].Value;
            ViewBag.HexCode = GenerateHexCode();
            return View("Index");
        }

        MatrixNode? node = memoryStore.Matrix.SearchById(emisorId);

        if (node == null || node.NodeType != "SATELLITE")
        {
            ViewBag.Error = localizer["Buf_ErrorEmitterMissing", emisorId].Value;
            ViewBag.HexCode = GenerateHexCode();
            return View("Index");
        }

        AbbNode packet = new AbbNode(hexCode, emisorId, destIp, priority, content);
        node.Buffer.Enqueue(packet);
        memoryStore.LogAudit.WriteEvent(
            "INFO",
            $"Mensaje '{hexCode}' encolado manualmente en {node.Id} con prioridad {priority} hacia la IP {destIp}."
        );

        TempData["SuccessMessage"] = localizer["Buf_EnqueueSuccess", hexCode, node.Id, priority].Value;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Dequeue(int row, int col)
    {
        LoadViewData();

        MatrixNode? node = memoryStore.Matrix.Search(row, col);

        if (node == null)
        {
            ViewBag.Error = localizer["Buf_ErrorNodeMissing"].Value;
            ViewBag.HexCode = GenerateHexCode();
            return View("Index");
        }

        if (node.NodeType != "SATELLITE")
        {
            ViewBag.Error = localizer["Buf_ErrorNodeNotSatellite"].Value;
            ViewBag.HexCode = GenerateHexCode();
            return View("Index");
        }

        if (node.Buffer.IsEmpty())
        {
            ViewBag.Error = localizer["Buf_ErrorBufferEmpty", node.Id].Value;
            ViewBag.HexCode = GenerateHexCode();
            return View("Index");
        }

        AbbNode? dequeued = node.Buffer.Dequeue();
        TempData["DequeuedHex"] = dequeued?.HexCode;
        TempData["DequeuedPriority"] = dequeued?.Priority;
        TempData["DequeuedDestIp"] = dequeued?.DestIp;
        TempData["SuccessMessage"] = localizer["Buf_DequeueSuccess", dequeued?.Priority ?? 0, node.Id].Value;
        return RedirectToAction(nameof(Index));
    }

    private void LoadViewData()
    {
        ViewBag.RowHeaders = memoryStore.Matrix.GetRowHeaders();
        ViewBag.TotalMessages = CountTotalMessages();
        ViewBag.HasMessages = HasAnyMessages();
        ViewBag.CurrentTick = memoryStore.CurrentTick;
        ViewBag.LastRelayTraceText = memoryStore.LastRelayTraceText;
        ViewBag.LastSimulationResult = memoryStore.LastSimulationResult;
    }

    private bool HayNodos()
    {
        return memoryStore.Matrix.GetRowHeaders() != null;
    }

    private int CountTotalMessages()
    {
        int total = 0;
        HeaderNode? rowHeader = memoryStore.Matrix.GetRowHeaders();

        while (rowHeader != null)
        {
            MatrixNode? current = rowHeader.Access;

            while (current != null)
            {
                if (current.NodeType == "SATELLITE")
                {
                    total += current.Buffer.Count;
                }
                current = current.Right;
            }

            rowHeader = rowHeader.Next;
        }

        return total;
    }

    private bool HasAnyMessages()
    {
        HeaderNode? rowHeader = memoryStore.Matrix.GetRowHeaders();

        while (rowHeader != null)
        {
            MatrixNode? current = rowHeader.Access;

            while (current != null)
            {
                if (current.NodeType == "SATELLITE" && !current.Buffer.IsEmpty())
                {
                    return true;
                }

                current = current.Right;
            }

            rowHeader = rowHeader.Next;
        }

        return false;
    }

    private string GenerateHexCode()
    {
        string code;

        do
        {
            code = Random.Shared.Next(0, 0x10000).ToString("X4");
        }
        while (HexCodeExistsInMatrix(code));

        return code;
    }

    private bool HexCodeExistsInMatrix(string hexCode)
    {
        HeaderNode? rowHeader = memoryStore.Matrix.GetRowHeaders();

        while (rowHeader != null)
        {
            MatrixNode? current = rowHeader.Access;

            while (current != null)
            {
                if (current.Buffer.ExistsHexCode(hexCode))
                {
                    return true;
                }

                current = current.Right;
            }

            rowHeader = rowHeader.Next;
        }

        return false;
    }
}
