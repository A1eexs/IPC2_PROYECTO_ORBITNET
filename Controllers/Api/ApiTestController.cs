using Microsoft.AspNetCore.Mvc;

namespace OrbitNet_NetCore.Controllers;

public class ApiTestController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}