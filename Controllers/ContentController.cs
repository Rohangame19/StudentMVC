using Microsoft.AspNetCore.Mvc;
using StudendMVC.Data;
using StudendMVC.Models;

namespace StudendMVC.Controllers
{
    public class ContentController : Controller
    {
        private readonly AppDbContext _db;
        public ContentController(AppDbContext db) => _db = db;

        public IActionResult Index() => View(_db.SiteContents.ToList());

        public IActionResult Edit(int id) => View(_db.SiteContents.Find(id));

        [HttpPost]
        public IActionResult Edit(SiteContent model)
        {
            _db.SiteContents.Update(model);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}