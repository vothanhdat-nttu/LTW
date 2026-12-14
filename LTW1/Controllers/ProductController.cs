using LTW1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LTW1.Controllers
{
    public class ProductController : Controller
    {
        private readonly PrdContext _context;

        public ProductController(PrdContext context)
        {
            _context = context;
        }

        // READ
        public IActionResult Index()
        {
            var products = _context.P1s
                .Include(x => x.Category)
                .ToList();

            return View(products);
        }

        // CREATE
        public IActionResult Create()
        {
            ViewBag.CategoryId = new SelectList(
                _context.Categories,
                "Id",
                "CategoryName"
            );

            return View();
        }

        [HttpPost]
        public IActionResult Create(P1 p)
        {
            if (ModelState.IsValid)
            {
                _context.P1s.Add(p);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(p);
        }

        // EDIT
        public IActionResult Edit(int id)
        {
            var product = _context.P1s.Find(id);

            if (product == null)
                return NotFound();

            ViewBag.CategoryId = new SelectList(
                _context.Categories,
                "Id",
                "CategoryName",
                product.CategoryId
            );

            return View(product);
        }

        [HttpPost]
        public IActionResult Edit(P1 p)
        {
            if (ModelState.IsValid)
            {
                _context.P1s.Update(p);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(p);
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            var product = _context.P1s.Find(id);

            if (product == null)
                return NotFound();

            _context.P1s.Remove(product);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}