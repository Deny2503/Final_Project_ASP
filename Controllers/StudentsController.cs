using Final_Project_ASP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Final_Project_ASP.Controllers
{
    public class StudentsController : Controller
    {
        private readonly AppDbContext _db;
        public StudentsController(AppDbContext db) => _db = db;

        public async Task<IActionResult> Index(string? search)
        {
            var q = _db.Students.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                q = q.Where(s => s.FirstName.Contains(search) || s.LastName.Contains(search) || s.Email.Contains(search));
                ViewBag.Search = search;
            }

            var list = await q.ToListAsync();
            return View(list);
        }

        public IActionResult Create() => View(new StudentCreateEditViewModel { DateOfBirth = DateTime.Today.AddYears(-18) });

        [HttpPost]
        public async Task<IActionResult> Create(StudentCreateEditViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var student = new Student
            {
                FirstName = vm.FirstName,
                LastName = vm.LastName,
                Email = vm.Email,
                DateOfBirth = vm.DateOfBirth
            };
            _db.Students.Add(student);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var s = await _db.Students.FindAsync(id);
            if (s == null) return NotFound();

            var vm = new StudentCreateEditViewModel
            {
                Id = s.Id,
                FirstName = s.FirstName,
                LastName = s.LastName,
                Email = s.Email,
                DateOfBirth = s.DateOfBirth
            };
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(StudentCreateEditViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);
            var s = await _db.Students.FindAsync(vm.Id);
            if (s == null) return NotFound();
            s.FirstName = vm.FirstName;
            s.LastName = vm.LastName;
            s.Email = vm.Email;
            s.DateOfBirth = vm.DateOfBirth;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var s = await _db.Students.Include(x => x.Enrollments).ThenInclude(e => e.Course).FirstOrDefaultAsync(x => x.Id == id);
            if (s == null) return NotFound();
            return View(s);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var s = await _db.Students.FindAsync(id);
            if (s == null) return NotFound();
            _db.Students.Remove(s);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
