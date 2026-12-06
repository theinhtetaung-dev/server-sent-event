using Microsoft.AspNetCore.Mvc;

namespace server_sent_event.MVC.Controllers;

public sealed class HomeController(IConfiguration configuration) : Controller
{
    public IActionResult Index()
    {
        ViewData["ApiBaseUrl"] = configuration["ProductApiBaseUrl"] ?? "http://localhost:5235";
        return View();
    }
}
