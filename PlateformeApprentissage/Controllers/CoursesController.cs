using Microsoft.AspNetCore.Mvc;
using PlateformeApprentissage.Data;
using PlateformeApprentissage.Models;
using Microsoft.EntityFrameworkCore;

namespace PlateformeApprentissage.Controllers
{
    public class CoursesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CoursesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Courses
        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var courses = await _context.Courses
                .Include(c => c.User) // Ajoutez cette ligne
                .Where(c => c.UserId == userId)
                .OrderByDescending(c => c.DateCreation)
                .ToListAsync();

            return View(courses);
        }

        // GET: Courses/Create
        public IActionResult Create()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            return View();
        }

        // POST: Courses/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Course course)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            course.UserId = userId.Value;
            course.DateCreation = DateTime.Now;

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Cours créé avec succès!";
            return RedirectToAction(nameof(Index));
        }

        // GET: Courses/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            if (id == null) return NotFound();

            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (course == null) return NotFound();

            return View(course);
        }

        // POST: Courses/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Course course)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            if (id != course.Id) return NotFound();

            var existingCourse = await _context.Courses
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (existingCourse == null) return NotFound();

            existingCourse.Titre = course.Titre;
            existingCourse.Description = course.Description;
            existingCourse.Contenu = course.Contenu;
            existingCourse.DureeHeures = course.DureeHeures;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Cours mis à jour avec succès!";
            return RedirectToAction(nameof(Index));
        }

        // GET: Courses/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            if (id == null) return NotFound();

            var course = await _context.Courses
                .Include(c => c.User) // Ajoutez cette ligne
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (course == null) return NotFound();

            return View(course);
        }

        // POST: Courses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (course != null)
            {
                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Cours supprimé avec succès!";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}