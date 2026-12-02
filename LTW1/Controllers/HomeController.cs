using LTW1.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace LTW1.Controllers
{
    public class HomeController : Controller
    {
        private readonly PrdContext _context;

        public HomeController(PrdContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            List<P1> products = _context.P1s.ToList();
            return View(products);
        }


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        public IActionResult ByCategory(int id)
        {
            var products = _context.P1s
                .Where(p => p.CategoryId == id).ToList();
            return View("Index", "products");

        }
    }
}
