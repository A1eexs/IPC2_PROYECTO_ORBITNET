using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using OrbitNet_NetCore.Data;
using OrbitNet_NetCore.Models;
using OrbitNet_NetCore.Services;
using LocalizedResource = OrbitNet_NetCore.Internacionalizacion.Internacionalizacion;

public class ReportsController : Controller
{
    private readonly OrbitNetMemoryStore memoryStore;
    private readonly IStringLocalizer<LocalizedResource> localizer;

    public ReportsController(
        OrbitNetMemoryStore memoryStore,
        IStringLocalizer<LocalizedResource> localizer)
    {
        this.memoryStore = memoryStore;
        this.localizer = localizer;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View(new ReportViewModel());
    }

    [HttpPost]
    public IActionResult MemoryLayout()
    {
        MatrixGraphvizService matrixGraphvizService = new MatrixGraphvizService();

        string dot = matrixGraphvizService.GenerateDot(memoryStore.Matrix);
        string svg = GraphvizCompilador.CompilarDotASvg(dot);

        ReportViewModel model = new ReportViewModel
        {
            Title = localizer["Rep_MemoryReportTitle"].Value,
            Description = localizer["Rep_MemoryReportDesc"].Value,
            Svg = svg
        };

        memoryStore.LogAudit.WriteEvent(
            "INFO",
            "Se genero el reporte de estado fisico de memoria."
        );

        return View("Index", model);
    }

    [HttpPost]
    public IActionResult BufferReport()
    {
        RelayRouteGraphvizService relayRouteGraphvizService = new RelayRouteGraphvizService();

        string dot = relayRouteGraphvizService.GenerateDot(
            memoryStore.Matrix,
            memoryStore.LastRelayTrace
        );

        int saltos = relayRouteGraphvizService.CountRouteHops(
            memoryStore.Matrix,
            memoryStore.LastRelayTrace
        );

        string svg = GraphvizCompilador.CompilarDotASvg(dot);

        ReportViewModel model = new ReportViewModel
        {
            Title = localizer["Rep_RouteReportTitle"].Value,
            Description =
                $"{localizer["Rep_RouteReportDesc"].Value}<br>" +
                $"{localizer["Rep_RouteEmitter"].Value} {memoryStore.LastRelayTrace?.EmitterId ?? "--"} &nbsp;&nbsp; " +
                $"{localizer["Rep_RouteDestination"].Value} {memoryStore.LastRelayTrace?.DestinationIp ?? "--"} &nbsp;&nbsp; " +
                $"{localizer["Rep_RouteHops"].Value} {saltos}<br>",
            Svg = svg
        };

        memoryStore.LogAudit.WriteEvent(
            "INFO",
            "Se genero el reporte de trazabilidad de ruta."
        );

        return View("Index", model);
    }

    [HttpPost]
    public IActionResult BufferStatusReport()
    {
        UnifiedBufferStatusGraphvizService service = new UnifiedBufferStatusGraphvizService();

        string dot = service.GenerateDot(memoryStore.Matrix);
        string svg = GraphvizCompilador.CompilarDotASvg(dot);

        ReportViewModel model = new ReportViewModel
        {
            Title = localizer["Rep_BufferReportTitle"].Value,
            Description = localizer["Rep_BufferReportDesc"].Value,
            Svg = svg
        };

        memoryStore.LogAudit.WriteEvent(
            "INFO",
            "Se genero el reporte unificado de buffers."
        );

        return View("Index", model);
    }
}
