using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using OrbitNet_NetCore.Data;
using LocalizedResource = OrbitNet_NetCore.Internacionalizacion.Internacionalizacion;

namespace OrbitNet_NetCore.Controllers;

public class SatellitesController : Controller
{
    private readonly OrbitNetMemoryStore memoryStore;
    private readonly IStringLocalizer<LocalizedResource> localizer;

    public SatellitesController(
        OrbitNetMemoryStore memoryStore,
        IStringLocalizer<LocalizedResource> localizer)
    {
        this.memoryStore = memoryStore;
        this.localizer = localizer;
    }

    public IActionResult Index()
    {
        ViewBag.SatelliteRows = memoryStore.SatellitesAvl.GenerateTableRowsHtml(
            localizer["Sat_TypeEcu"].Value,
            localizer["Sat_TypePol"].Value,
            localizer["Common_NotAvailable"].Value);

        return View();
    }
}
