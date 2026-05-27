using Microsoft.AspNetCore.Mvc;
using PRUEBA_EXA.Models;
using System.Diagnostics;

namespace PRUEBA_EXA.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Historia()
        {
            return View();
        }

        public IActionResult MejorEquipo()
        {
            return View();
        }

        public IActionResult Copas()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
