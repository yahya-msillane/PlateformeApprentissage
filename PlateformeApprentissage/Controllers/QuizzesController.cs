using Microsoft.AspNetCore.Mvc;
using PlateformeApprentissage.Data;
using PlateformeApprentissage.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PlateformeApprentissage.Controllers
{
    public class QuizzesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public QuizzesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Quizzes
        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var quizzes = await _context.Quizzes
                .Include(q => q.Course)
                .Include(q => q.User)
                .Where(q => q.UserId == userId)
                .OrderByDescending(q => q.DateCreation)
                .ToListAsync();

            return View(quizzes);
        }

        // GET: Quizzes/Create
        public async Task<IActionResult> Create()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var courses = await _context.Courses
                .Where(c => c.UserId == userId)
                .ToListAsync();

            ViewBag.Courses = new SelectList(courses, "Id", "Titre");

            return View();
        }

        // POST: Quizzes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Quiz quiz)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            quiz.UserId = userId.Value;
            quiz.DateCreation = DateTime.Now;

            _context.Quizzes.Add(quiz);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Quiz créé avec succès!";
            return RedirectToAction(nameof(Index));
        }

        // GET: Quizzes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            if (id == null) return NotFound();

            var quiz = await _context.Quizzes
                .FirstOrDefaultAsync(q => q.Id == id && q.UserId == userId);

            if (quiz == null) return NotFound();

            var courses = await _context.Courses
                .Where(c => c.UserId == userId)
                .ToListAsync();

            ViewBag.Courses = new SelectList(courses, "Id", "Titre", quiz.CourseId);

            return View(quiz);
        }

        // POST: Quizzes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Quiz quiz)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            if (id != quiz.Id) return NotFound();

            var existingQuiz = await _context.Quizzes
                .FirstOrDefaultAsync(q => q.Id == id && q.UserId == userId);

            if (existingQuiz == null) return NotFound();

            existingQuiz.Titre = quiz.Titre;
            existingQuiz.Question = quiz.Question;
            existingQuiz.OptionA = quiz.OptionA;
            existingQuiz.OptionB = quiz.OptionB;
            existingQuiz.OptionC = quiz.OptionC;
            existingQuiz.OptionD = quiz.OptionD;
            existingQuiz.ReponseCorrecte = quiz.ReponseCorrecte;
            existingQuiz.CourseId = quiz.CourseId;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Quiz mis à jour avec succès!";
            return RedirectToAction(nameof(Index));
        }

        // GET: Quizzes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            if (id == null) return NotFound();

            var quiz = await _context.Quizzes
                .Include(q => q.Course)
                .Include(q => q.User)
                .FirstOrDefaultAsync(q => q.Id == id && q.UserId == userId);

            if (quiz == null) return NotFound();

            return View(quiz);
        }

        // POST: Quizzes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var quiz = await _context.Quizzes
                .FirstOrDefaultAsync(q => q.Id == id && q.UserId == userId);

            if (quiz != null)
            {
                _context.Quizzes.Remove(quiz);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Quiz supprimé avec succès!";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
