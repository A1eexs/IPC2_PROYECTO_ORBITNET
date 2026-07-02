using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using OrbitNet_NetCore.Data;
using OrbitNet_NetCore.Models;
using OrbitNet_NetCore.Services;
using OrbitNet_NetCore.Structures.OrthogonalMatrix;
using OrbitNet_NetCore.Validators;
using LocalizedResource = OrbitNet_NetCore.Internacionalizacion.Internacionalizacion;

namespace OrbitNet_NetCore.Controllers;

public class MatrixController : Controller
{
    private readonly OrbitNetMemoryStore memoryStore;
    private readonly IStringLocalizer<LocalizedResource> localizer;

    public MatrixController(
        OrbitNetMemoryStore memoryStore,
        IStringLocalizer<LocalizedResource> localizer)
    {
        this.memoryStore = memoryStore;
        this.localizer = localizer;
    }

    public IActionResult Index()
    {
        MatrixGraphvizService matrixGraphvizService = new MatrixGraphvizService();

        string dot = matrixGraphvizService.GenerateDot(memoryStore.Matrix);
        string svg = GraphvizCompilador.CompilarDotASvg(dot);

        ViewBag.MatrixSvg = svg;

        return View();
    }

    [HttpPost]
    public IActionResult InsertNode(
        int row,
        int col,
        string id,
        string name,
        string nodeKind,
        string? ipAddress,
        string? frequency,
        string? coordinates)
    {
        OrbitNetRegexValidator validator = new OrbitNetRegexValidator();

        id = id?.Trim() ?? "";
        name = name?.Trim() ?? "";
        nodeKind = nodeKind?.Trim() ?? "";
        ipAddress = ipAddress?.Trim() ?? "";
        frequency = frequency?.Trim() ?? "";
        coordinates = coordinates?.Trim() ?? "";

        if (row < -90 || row > 90 || col < -180 || col > 180)
        {
            memoryStore.LogAudit.WriteEvent(
                "WARNING",
                $"Intento de insercion rechazado en matriz: coordenadas fuera de rango [{row},{col}] para el nodo '{id}'."
            );
            TempData["AlertType"] = "warning";
            TempData["AlertMessage"] = localizer["Matrix_RowColRange"].Value;
            return RedirectToAction("Index");
        }

        if (memoryStore.Matrix.Search(row, col) != null)
        {
            memoryStore.LogAudit.WriteEvent(
                "ERROR",
                $"Insercion rechazada en matriz: la posicion [{row},{col}] ya esta ocupada."
            );
            TempData["AlertType"] = "danger";
            TempData["AlertMessage"] = localizer["Matrix_PositionOccupied", row, col].Value;
            return RedirectToAction("Index");
        }

        if (memoryStore.Matrix.ExistsId(id))
        {
            memoryStore.LogAudit.WriteEvent(
                "ERROR",
                $"Insercion rechazada en matriz: ya existe un nodo con el ID '{id}'."
            );
            TempData["AlertType"] = "danger";
            TempData["AlertMessage"] = localizer["Matrix_IdExists", id].Value;
            return RedirectToAction("Index");
        }

        if (nodeKind == "antena")
        {
            coordinates = $"{row},{col}";
        }

        var validation = validator.ValidarDatos(
            id,
            name,
            ipAddress,
            frequency,
            coordinates,
            nodeKind
        );

        if (!validation.EsValido)
        {
            memoryStore.LogAudit.WriteEvent(
                "ERROR",
                $"Insercion rechazada en matriz para el nodo '{id}': {validation.MensajeError}"
            );
            TempData["AlertType"] = "danger";
            TempData["AlertMessage"] = validation.MensajeError;
            return RedirectToAction("Index");
        }

        if (!string.IsNullOrWhiteSpace(ipAddress) && memoryStore.Matrix.ExistsIp(ipAddress))
        {
            memoryStore.LogAudit.WriteEvent(
                "ERROR",
                $"Insercion rechazada en matriz: la IP '{ipAddress}' ya existe."
            );
            TempData["AlertType"] = "danger";
            TempData["AlertMessage"] = localizer["Matrix_IpExists", ipAddress].Value;
            return RedirectToAction("Index");
        }

        if (!string.IsNullOrWhiteSpace(frequency) && memoryStore.Matrix.ExistsFrequency(frequency))
        {
            memoryStore.LogAudit.WriteEvent(
                "ERROR",
                $"Insercion rechazada en matriz: la frecuencia '{frequency}' ya existe."
            );
            TempData["AlertType"] = "danger";
            TempData["AlertMessage"] = localizer["Matrix_FrequencyExists", frequency].Value;
            return RedirectToAction("Index");
        }

        string nodeType = nodeKind == "antena" ? "ANTENNA" : "SATELLITE";

        bool inserted = memoryStore.Matrix.Insert(
            row,
            col,
            id,
            name,
            nodeType,
            ipAddress,
            frequency
        );

        if (!inserted)
        {
            memoryStore.LogAudit.WriteEvent(
                "ERROR",
                $"Fallo al insertar en matriz el nodo '{id}' en la posicion [{row},{col}]."
            );
            TempData["AlertType"] = "danger";
            TempData["AlertMessage"] = localizer["Matrix_InsertFailed"].Value;
            return RedirectToAction("Index");
        }

        if (nodeKind == "ecuatorial")
        {
            Satellite satellite = new Satellite(
                id,
                name,
                ipAddress,
                null
            );

            memoryStore.SatellitesAvl.Insert(satellite);
            memoryStore.SatellitesBst.Insert(satellite.Id, satellite);
        }
        else if (nodeKind == "polar")
        {
            Satellite satellite = new Satellite(
                id,
                name,
                null,
                frequency
            );

            memoryStore.SatellitesAvl.Insert(satellite);
            memoryStore.SatellitesBst.Insert(satellite.Id, satellite);
        }

        memoryStore.LogAudit.WriteEvent(
            "INFO",
            $"Nodo '{id}' de tipo '{nodeType}' insertado correctamente en la matriz en la posicion [{row},{col}]."
        );

        TempData["AlertType"] = "success";
        TempData["AlertMessage"] = localizer["Matrix_InsertSuccess"].Value;

        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult DeleteNode(int row, int col)
    {
        if (row < -90 || row > 90 || col < -180 || col > 180)
        {
            memoryStore.LogAudit.WriteEvent(
                "WARNING",
                $"Intento de eliminacion rechazado en matriz: coordenadas fuera de rango [{row},{col}]."
            );
            TempData["AlertType"] = "warning";
            TempData["AlertMessage"] = localizer["Matrix_RowColRange"].Value;
            return RedirectToAction("Index");
        }

        MatrixNode? node = memoryStore.Matrix.Search(row, col);

        if (node == null)
        {
            memoryStore.LogAudit.WriteEvent(
                "WARNING",
                $"Eliminacion rechazada en matriz: no existe nodo en la posicion [{row},{col}]."
            );
            TempData["AlertType"] = "warning";
            TempData["AlertMessage"] = localizer["Matrix_NodeMissing", row, col].Value;
            return RedirectToAction("Index");
        }

        string deletedId = node.Id;
        string deletedType = node.NodeType;

        bool deleted = memoryStore.Matrix.Delete(row, col);

        if (deleted && deletedType == "SATELLITE")
        {
            memoryStore.SatellitesAvl.Delete(deletedId);
            memoryStore.SatellitesBst.Delete(deletedId);
        }

        if (deleted)
        {
            memoryStore.LogAudit.WriteEvent(
                "INFO",
                $"Nodo '{deletedId}' eliminado correctamente de la matriz en la posicion [{row},{col}]."
            );
            TempData["AlertType"] = "success";
            TempData["AlertMessage"] = localizer["Matrix_DeleteSuccess", deletedId, row, col].Value;
        }
        else
        {
            memoryStore.LogAudit.WriteEvent(
                "ERROR",
                $"No se pudo eliminar el nodo '{deletedId}' de la matriz en la posicion [{row},{col}]."
            );
            TempData["AlertType"] = "danger";
            TempData["AlertMessage"] = localizer["Matrix_DeleteFailed", row, col].Value;
        }

        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult ClearAll()
    {
        memoryStore.ClearAll();
        memoryStore.LogAudit.WriteEvent(
            "INFO",
            "Se ejecuto la purga total de memoria."
        );

        TempData["AlertType"] = "success";
        TempData["AlertMessage"] = localizer["Matrix_PurgeSuccess"].Value;

        return RedirectToAction("Index");
    }
}
