using Final_Project_ASP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Final_Project_ASP.Controllers
{
    public class EnrollmentsController : Controller
    {
        private readonly AppDbContext _db;
        public EnrollmentsController(AppDbContext db) => _db = db;

        public async Task<IActionResult> Create()
        {
            ViewBag.Students = new SelectList(await _db.Students.ToListAsync(), "Id", "Email");
            ViewBag.Courses = new SelectList(await _db.Courses.ToListAsync(), "Id", "Title");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Enrollment enrollment)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Students = new SelectList(await _db.Students.ToListAsync(), "Id", "Email", enrollment.StudentId);
                ViewBag.Courses = new SelectList(await _db.Courses.ToListAsync(), "Id", "Title", enrollment.CourseId);
                return View(enrollment);
            }

            var exists = await _db.Enrollments.AnyAsync(e => e.StudentId == enrollment.StudentId && e.CourseId == enrollment.CourseId);
            if (exists)
            {
                ModelState.AddModelError("", "Student already enrolled in this course.");
                ViewBag.Students = new SelectList(await _db.Students.ToListAsync(), "Id", "Email", enrollment.StudentId);
                ViewBag.Courses = new SelectList(await _db.Courses.ToListAsync(), "Id", "Title", enrollment.CourseId);
                return View(enrollment);
            }

            _db.Enrollments.Add(enrollment);
            await _db.SaveChangesAsync();
            return RedirectToAction("Details", "Courses", new { id = enrollment.CourseId });
        }

        public async Task<IActionResult> Delete(int id)
        {
            var e = await _db.Enrollments.FindAsync(id);
            if (e == null) return NotFound();
            _db.Enrollments.Remove(e);
            await _db.SaveChangesAsync();
            return RedirectToAction("Details", "Courses", new { id = e.CourseId });
        }
    }
}
