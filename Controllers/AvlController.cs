using Microsoft.AspNetCore.Mvc;
using OrbitNet_NetCore.Data;
using OrbitNet_NetCore.Structures.AVL;

namespace OrbitNet_NetCore.Controllers;

public class AvlController : Controller
{
    private readonly OrbitNetMemoryStore memoryStore;

    public AvlController(OrbitNetMemoryStore memoryStore)
    {
        this.memoryStore = memoryStore;
    }

    public IActionResult Index()
    {
        ViewBag.AvlAscii = memoryStore.SatellitesAvl.GetAsciiTree();
        return View();
    }
}