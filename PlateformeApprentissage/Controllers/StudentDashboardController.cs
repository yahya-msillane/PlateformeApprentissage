
using Microsoft.AspNetCore.Mvc;
using PlateformeApprentissage.Data;
using Microsoft.EntityFrameworkCore;

namespace PlateformeApprentissage.Controllers
{
    public class StudentDashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentDashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var user = await _context.Users.FindAsync(userId);
            if (user == null || user.Role != "Student")
            {
                return RedirectToAction("Index", "Home");
            }

            var enrollmentsCount = await _context.Enrollments
                .CountAsync(e => e.UserId == userId && !e.IsCompleted);

            var completedCoursesCount = await _context.Enrollments
                .CountAsync(e => e.UserId == userId && e.IsCompleted);

            var quizAttemptsCount = await _context.QuizAttempts
                .CountAsync(qa => qa.UserId == userId);

            var totalCourses = await _context.Courses.CountAsync();

            // Récupérer les derniers cours ajoutés
            var latestCourses = await _context.Courses
                .Include(c => c.User)
                .OrderByDescending(c => c.DateCreation)
                .Take(4)
                .ToListAsync();

            // Récupérer les cours où l'étudiant est inscrit
            var myEnrollments = await _context.Enrollments
                .Where(e => e.UserId == userId)
                .Include(e => e.Course)
                .OrderByDescending(e => e.EnrollmentDate)
                .Take(4)
                .ToListAsync();

            // Récupérer les derniers quiz passés
            var latestQuizAttempts = await _context.QuizAttempts
                .Where(qa => qa.UserId == userId)
                .Include(qa => qa.Quiz)
                .ThenInclude(q => q.Course)
                .OrderByDescending(qa => qa.AttemptDate)
                .Take(4)
                .ToListAsync();

            ViewBag.EnrollmentsCount = enrollmentsCount;
            ViewBag.CompletedCoursesCount = completedCoursesCount;
            ViewBag.QuizAttemptsCount = quizAttemptsCount;
            ViewBag.TotalCourses = totalCourses;

            // Passer les données dynamiques
            ViewBag.LatestCourses = latestCourses;
            ViewBag.MyEnrollments = myEnrollments;
            ViewBag.LatestQuizAttempts = latestQuizAttempts;

            // Calculer le taux de réussite
            var totalQuizAttempts = await _context.QuizAttempts
                .CountAsync(qa => qa.UserId == userId);
            var successfulAttempts = await _context.QuizAttempts
                .CountAsync(qa => qa.UserId == userId && qa.IsCorrect);

            ViewBag.SuccessRate = totalQuizAttempts > 0 ?
                Math.Round((successfulAttempts * 100.0) / totalQuizAttempts, 1) : 0;

            return View();
        }
    }
}
