using Final_Project_ASP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Final_Project_ASP.Controllers
{
    public class CoursesController : Controller
    {
        private readonly AppDbContext _db;
        public CoursesController(AppDbContext db) => _db = db;

        public async Task<IActionResult> Index([FromQuery] CourseFilterViewModel filter)
        {
            var q = _db.Courses.Include(c => c.Instructor).Include(c => c.Enrollments).AsQueryable();

            if (filter.InstructorId.HasValue)
                q = q.Where(c => c.InstructorId == filter.InstructorId.Value);

            if (filter.MinStudents.HasValue)
                q = q.Where(c => c.Enrollments!.Count >= filter.MinStudents.Value);

            ViewBag.Instructors = await _db.Instructors.ToListAsync();
            ViewBag.Filter = filter;

            var list = await q.ToListAsync();
            return View(list);
        }

        public async Task<IActionResult> Details(int id)
        {
            var course = await _db.Courses
                .Include(c => c.Instructor)
                .Include(c => c.Enrollments).ThenInclude(e => e.Student)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course == null) return NotFound();

            var vm = new CourseDetailsViewModel
            {
                Course = course,
                StudentCount = course.Enrollments?.Count ?? 0
            };
            return View(vm);
        }

        public IActionResult Create()
        {
            ViewBag.Instructors = _db.Instructors.ToList();
            return View(new Course());
        }

        [HttpPost]
        public async Task<IActionResult> Create(Course course)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Instructors = _db.Instructors.ToList();
                return View(course);
            }
            _db.Courses.Add(course);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var c = await _db.Courses.FindAsync(id);
            if (c == null) return NotFound();
            ViewBag.Instructors = _db.Instructors.ToList();
            return View(c);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Course course)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Instructors = _db.Instructors.ToList();
                return View(course);
            }
            _db.Courses.Update(course);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var c = await _db.Courses.FindAsync(id);
            if (c == null) return NotFound();
            _db.Courses.Remove(c);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
