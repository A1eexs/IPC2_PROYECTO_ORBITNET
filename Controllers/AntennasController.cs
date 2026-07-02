using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using OrbitNet_NetCore.Data;
using LocalizedResource = OrbitNet_NetCore.Internacionalizacion.Internacionalizacion;

namespace OrbitNet_NetCore.Controllers;

public class AntennasController : Controller
{
    private readonly OrbitNetMemoryStore memoryStore;
    private readonly IStringLocalizer<LocalizedResource> localizer;

    public AntennasController(
        OrbitNetMemoryStore memoryStore,
        IStringLocalizer<LocalizedResource> localizer)
    {
        this.memoryStore = memoryStore;
        this.localizer = localizer;
    }

    public IActionResult Index()
    {
        ViewBag.AntennaRows = memoryStore.Matrix.GenerateAntennaRowsHtml(
            localizer["Common_NotAvailable"].Value);

        return View();
    }
}
