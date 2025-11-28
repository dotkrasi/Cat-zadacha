using Kotki.Data;
using Kotki.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KotkiWebApp.Controllers
{
    public class CatsController : Controller
    {

        private readonly KotkiDbContext _context;

        public CatsController(KotkiDbContext context)
        {
            _context = context;
        }


        public IActionResult Index()
        {
            var cats = _context.Cats.ToList();
            return View(cats);
        }

        public IActionResult Create()
        {
            ViewBag.Breeds = new SelectList(_context.Breeds, "ID", "Title");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Cat cat)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Breeds = new SelectList(_context.Breeds, "ID", "Title");
                return View(cat);
            }

            _context.Cats.Add(cat);
            await _context.SaveChangesAsync();
            return RedirectToAction("Create");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            ViewBag.Breeds = new SelectList(_context.Breeds, "ID", "Title");
            var breed = await _context.Cats.FindAsync(id);
            if (breed == null)
            {
                return NotFound();
            }
            return View(breed);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(Cat cat)
        {
            _context.Update(cat);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Delete(Guid id)
        {
            var breed = await _context.Cats.FirstOrDefaultAsync(x => x.ID == id);
            if (breed == null)
            {
                return NotFound();
            }
            _context.Cats.Remove(breed);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
