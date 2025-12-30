using Microsoft.AspNetCore.Mvc;
using PlateformeApprentissage.Data;
using PlateformeApprentissage.Models;
using Microsoft.EntityFrameworkCore;

namespace PlateformeApprentissage.Controllers
{
    public class StudentQuizzesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentQuizzesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Course quizzes
        public async Task<IActionResult> CourseQuizzes(int? id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            if (id == null)
            {
                TempData["Error"] = "ID du cours non spécifié";
                return RedirectToAction("Index", "StudentCourses");
            }

            var course = await _context.Courses
                .Include(c => c.Quizzes)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course == null)
            {
                TempData["Error"] = "Cours non trouvé";
                return RedirectToAction("Index", "StudentCourses");
            }

            var enrollment = await _context.Enrollments
                .FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == id);

            if (enrollment == null)
            {
                TempData["Error"] = "Vous devez vous inscrire au cours pour accéder aux quiz.";
                return RedirectToAction("Details", "StudentCourses", new { id = id });
            }

            var quizIds = course.Quizzes.Select(q => q.Id).ToList();
            var attempts = new Dictionary<int, QuizAttempt>();

            if (quizIds.Any())
            {
                var userAttempts = await _context.QuizAttempts
                    .Where(qa => qa.UserId == userId && quizIds.Contains(qa.QuizId))
                    .ToListAsync();

                foreach (var attempt in userAttempts)
                    attempts[attempt.QuizId] = attempt;
            }

            ViewBag.QuizAttempts = attempts;
            ViewBag.Enrollment = enrollment;

            return View(course);
        }

        // GET: Take a quiz
        public async Task<IActionResult> TakeQuiz(int? id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            if (id == null)
            {
                TempData["Error"] = "ID du quiz non spécifié";
                return RedirectToAction("Index", "StudentCourses");
            }

            var quiz = await _context.Quizzes
                .Include(q => q.Course)
                .FirstOrDefaultAsync(q => q.Id == id);

            if (quiz == null)
            {
                TempData["Error"] = "Quiz non trouvé";
                return RedirectToAction("Index", "StudentCourses");
            }

            if (quiz.CourseId.HasValue)
            {
                var enrollment = await _context.Enrollments
                    .FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == quiz.CourseId.Value);

                if (enrollment == null)
                {
                    TempData["Error"] = "Vous devez vous inscrire au cours pour passer ce quiz.";
                    return RedirectToAction("Details", "StudentCourses", new { id = quiz.CourseId.Value });
                }
            }

            var previousAttempts = await _context.QuizAttempts
                .Where(qa => qa.UserId == userId && qa.QuizId == id)
                .OrderByDescending(qa => qa.AttemptDate)
                .ToListAsync();

            ViewBag.PreviousAttempts = previousAttempts;
            ViewBag.HasAttempted = previousAttempts.Any();
            ViewBag.BestScore = previousAttempts.Any() ? previousAttempts.Max(a => a.Score) : 0;

            return View(quiz);
        }

        // POST: Submit quiz answer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitQuiz(int quizId, string selectedAnswer)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                TempData["Error"] = "Vous devez être connecté pour soumettre un quiz.";
                return RedirectToAction("Login", "Account");
            }

            if (string.IsNullOrEmpty(selectedAnswer))
            {
                TempData["Error"] = "Veuillez sélectionner une réponse.";
                return RedirectToAction("TakeQuiz", new { id = quizId });
            }

            var quiz = await _context.Quizzes
                .Include(q => q.Course)
                .FirstOrDefaultAsync(q => q.Id == quizId);

            if (quiz == null)
            {
                TempData["Error"] = "Quiz non trouvé.";
                return RedirectToAction("Index", "StudentCourses");
            }

            bool isCorrect = selectedAnswer == quiz.ReponseCorrecte;
            int score = isCorrect ? 100 : 0;

            var attempt = new QuizAttempt
            {
                UserId = userId.Value,
                QuizId = quizId,
                SelectedAnswer = selectedAnswer,
                IsCorrect = isCorrect,
                Score = score,
                AttemptDate = DateTime.Now
            };

            try
            {
                _context.QuizAttempts.Add(attempt);
                await _context.SaveChangesAsync();

                if (isCorrect)
                    TempData["Success"] = "Correct! Félicitations!";
                else
                    TempData["Info"] = $"Incorrect. La bonne réponse était: {quiz.ReponseCorrecte}";

                return RedirectToAction(nameof(QuizResult), new { id = attempt.Id });
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Une erreur est survenue lors de la soumission du quiz.";
                Console.WriteLine($"Erreur lors de la soumission du quiz: {ex.Message}");
                return RedirectToAction("TakeQuiz", new { id = quizId });
            }
        }

        // GET: Quiz result
        public async Task<IActionResult> QuizResult(int? id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            if (id == null)
                return RedirectToAction("Index", "StudentCourses");

            var attempt = await _context.QuizAttempts
                .Include(qa => qa.Quiz)
                .ThenInclude(q => q.Course)
                .FirstOrDefaultAsync(qa => qa.Id == id && qa.UserId == userId);

            if (attempt == null)
            {
                TempData["Error"] = "Résultat non trouvé";
                return RedirectToAction("Index", "StudentCourses");
            }

            return View(attempt);
        }

        // GET: My quiz history
        public async Task<IActionResult> MyQuizHistory()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var attempts = await _context.QuizAttempts
                .Where(qa => qa.UserId == userId)
                .Include(qa => qa.Quiz)
                .ThenInclude(q => q.Course)
                .OrderByDescending(qa => qa.AttemptDate)
                .ToListAsync();

            var totalAttempts = attempts.Count;
            var correctAttempts = attempts.Count(a => a.IsCorrect);
            var averageScore = totalAttempts > 0 ? attempts.Average(a => a.Score) : 0;

            ViewBag.TotalAttempts = totalAttempts;
            ViewBag.CorrectAttempts = correctAttempts;
            ViewBag.AverageScore = averageScore.ToString("0.00");

            return View(attempts);
        }
    }
}
