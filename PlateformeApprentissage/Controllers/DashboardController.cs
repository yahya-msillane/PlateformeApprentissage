
using Microsoft.AspNetCore.Mvc;
using PlateformeApprentissage.Data;
using Microsoft.EntityFrameworkCore;

namespace PlateformeApprentissage.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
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

            // Vérifier si l'utilisateur est Admin
            var user = await _context.Users.FindAsync(userId);
            if (user == null || user.Role != "Admin")
            {
                TempData["Error"] = "Accès réservé aux administrateurs";
                return RedirectToAction("Index", "Home");
            }

            // Statistiques globales
            var coursesCount = await _context.Courses.CountAsync();
            var quizzesCount = await _context.Quizzes.CountAsync();
            var certificatesCount = await _context.Certificates.CountAsync();
            var usersCount = await _context.Users.CountAsync();
            var studentsCount = await _context.Users.CountAsync(u => u.Role == "Student");
            var enrollmentsCount = await _context.Enrollments.CountAsync();

            // Récupérer les derniers ajouts
            var latestCourses = await _context.Courses
                .Include(c => c.User)
                .OrderByDescending(c => c.DateCreation)
                .Take(5)
                .ToListAsync();

            var latestUsers = await _context.Users
                .OrderByDescending(u => u.DateInscription)
                .Take(5)
                .ToListAsync();

            var latestEnrollments = await _context.Enrollments
                .Include(e => e.User)
                .Include(e => e.Course)
                .OrderByDescending(e => e.EnrollmentDate)
                .Take(5)
                .ToListAsync();

            ViewBag.CoursesCount = coursesCount;
            ViewBag.QuizzesCount = quizzesCount;
            ViewBag.CertificatesCount = certificatesCount;
            ViewBag.UsersCount = usersCount;
            ViewBag.StudentsCount = studentsCount;
            ViewBag.EnrollmentsCount = enrollmentsCount;

            // Passer les données dynamiques à la vue
            ViewBag.LatestCourses = latestCourses;
            ViewBag.LatestUsers = latestUsers;
            ViewBag.LatestEnrollments = latestEnrollments;

            // Calculer les statistiques de progression
            ViewBag.TodayCourses = await _context.Courses
                .CountAsync(c => c.DateCreation.Date == DateTime.Today);
            ViewBag.WeekEnrollments = await _context.Enrollments
                .CountAsync(e => e.EnrollmentDate >= DateTime.Now.AddDays(-7));

            return View();
        }
    }
}
