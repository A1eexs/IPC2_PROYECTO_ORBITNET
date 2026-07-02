using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using OrbitNet_NetCore.Models;
using OrbitNet_NetCore.Services;
using OrbitNet_NetCore.Data;
using LocalizedResource = OrbitNet_NetCore.Internacionalizacion.Internacionalizacion;

namespace OrbitNet_NetCore.Controllers;

public class HomeController : Controller
{
    private readonly OrbitNetMemoryStore memoryStore;
    private readonly IStringLocalizer<LocalizedResource> localizer;

    public HomeController(
        OrbitNetMemoryStore memoryStore,
        IStringLocalizer<LocalizedResource> localizer)
    {
        this.memoryStore = memoryStore;
        this.localizer = localizer;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Index(IFormFile xmlFile)
    {
        if (xmlFile == null || xmlFile.Length == 0)
        {
            ViewBag.Message = localizer["Home_SelectXmlMessage"].Value;
            return View();
        }

        using StreamReader reader = new StreamReader(xmlFile.OpenReadStream());
        string xmlContent = await reader.ReadToEndAsync();

        XmlIngestionService service = new XmlIngestionService(memoryStore);
        XmlLoadResult result = service.ProcessXml(xmlContent);

        ViewBag.Message = result.Message;

        return View();
    }

    [HttpPost]
    public IActionResult ClearLogs()
    {
        memoryStore.LogAudit.Clear();
        return RedirectToAction("Index");
    }
}
