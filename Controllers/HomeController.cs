using Microsoft.AspNetCore.Mvc;
using StudendMVC.Data;
using StudendMVC.Models;
using System.Diagnostics;

namespace StudendMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;

            public HomeController(AppDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            ViewBag.HomeTitle = _db.SiteContents
                .FirstOrDefault(c => c.Key == "HomeTitle")?.Value ?? "Welcom to Student mvc";
            return View();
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
    }
}
