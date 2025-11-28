using Kotki.Data;
using Kotki.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Diagnostics;

namespace KotkiWebApp.Controllers
{
    public class BreedsController : Controller
    {
        private readonly KotkiDbContext _context;

        public BreedsController(KotkiDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var breeds = _context.Breeds.ToList();
            return View(breeds);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Breed breed)
        {
            _context.Breeds.Add(breed);
            await _context.SaveChangesAsync();
            return RedirectToAction("Create");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(Guid id)
        {
            var breed = await _context.Breeds.FindAsync(id);
            if (breed == null)
            {
                return NotFound();
            }
            _context.Breeds.Remove(breed);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
