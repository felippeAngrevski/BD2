using System.Diagnostics;
using Imobiliaria.Data;
using Imobiliaria.Models;
using Microsoft.AspNetCore.Mvc;

namespace Imobiliaria.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ImobiContext _context;

        public HomeController(ILogger<HomeController> logger, ImobiContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index() => View(_context.Residentes.ToList());
        

        public IActionResult Privacy()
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
