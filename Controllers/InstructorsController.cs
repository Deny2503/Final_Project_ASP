using Final_Project_ASP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Final_Project_ASP.Controllers
{
    public class InstructorsController : Controller
    {
        private readonly AppDbContext _db;
        public InstructorsController(AppDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var list = await _db.Instructors.Include(i => i.Courses).ToListAsync();
            return View(list);
        }

        public IActionResult Create() => View(new Instructor());

        [HttpPost]
        public async Task<IActionResult> Create(Instructor instructor)
        {
            if (!ModelState.IsValid) return View(instructor);
            _db.Instructors.Add(instructor);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var i = await _db.Instructors.FindAsync(id);
            if (i == null) return NotFound();
            return View(i);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Instructor inst)
        {
            if (!ModelState.IsValid) return View(inst);
            _db.Instructors.Update(inst);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var i = await _db.Instructors.FindAsync(id);
            if (i == null) return NotFound();
            _db.Instructors.Remove(i);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
