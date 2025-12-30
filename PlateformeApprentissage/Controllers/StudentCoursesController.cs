using Microsoft.AspNetCore.Mvc;
using PlateformeApprentissage.Data;
using PlateformeApprentissage.Models;
using Microsoft.EntityFrameworkCore;

namespace PlateformeApprentissage.Controllers
{
    public class StudentCoursesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentCoursesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Browse all available courses
        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var user = await _context.Users.FindAsync(userId);
            if (user == null || user.Role != "Student")
            {
                TempData["Error"] = "Accès réservé aux étudiants";
                return RedirectToAction("Index", "Home");
            }

            var courses = await _context.Courses
                .Include(c => c.User)
                .Include(c => c.Quizzes)
                .OrderByDescending(c => c.DateCreation)
                .ToListAsync();

            var userEnrollments = await _context.Enrollments
                .Where(e => e.UserId == userId)
                .Select(e => e.CourseId)
                .ToListAsync();

            ViewBag.UserEnrollments = userEnrollments;
            return View(courses);
        }

        // GET: Course details
        public async Task<IActionResult> Details(int? id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var user = await _context.Users.FindAsync(userId);
            if (user == null || user.Role != "Student")
            {
                TempData["Error"] = "Accès réservé aux étudiants";
                return RedirectToAction("Index", "Home");
            }

            if (id == null)
                return NotFound();

            var course = await _context.Courses
                .Include(c => c.User)
                .Include(c => c.Quizzes)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course == null)
                return NotFound();

            var enrollment = await _context.Enrollments
                .FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == id);

            ViewBag.IsEnrolled = enrollment != null;
            ViewBag.Enrollment = enrollment;

            return View(course);
        }

        // POST: Enroll in a course
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Enroll(int courseId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var user = await _context.Users.FindAsync(userId);
            if (user == null || user.Role != "Student")
            {
                TempData["Error"] = "Accès réservé aux étudiants";
                return RedirectToAction("Index", "Home");
            }

            var course = await _context.Courses.FindAsync(courseId);
            if (course == null)
            {
                TempData["Error"] = "Cours non trouvé";
                return RedirectToAction(nameof(Index));
            }

            var existingEnrollment = await _context.Enrollments
                .FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == courseId);

            if (existingEnrollment == null)
            {
                var enrollment = new Enrollment
                {
                    UserId = userId.Value,
                    CourseId = courseId,
                    EnrollmentDate = DateTime.Now
                };

                _context.Enrollments.Add(enrollment);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Inscription au cours réussie!";
            }
            else
            {
                TempData["Info"] = "Vous êtes déjà inscrit à ce cours.";
            }

            return RedirectToAction(nameof(Details), new { id = courseId });
        }

        // GET: My enrolled courses
        public async Task<IActionResult> MyCourses()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var user = await _context.Users.FindAsync(userId);
            if (user == null || user.Role != "Student")
            {
                TempData["Error"] = "Accès réservé aux étudiants";
                return RedirectToAction("Index", "Home");
            }

            var enrollments = await _context.Enrollments
                .Where(e => e.UserId == userId)
                .Include(e => e.Course)
                    .ThenInclude(c => c.User)
                .Include(e => e.Course)
                    .ThenInclude(c => c.Quizzes)
                .OrderByDescending(e => e.EnrollmentDate)
                .ToListAsync();

            return View(enrollments);
        }

        // POST: Mark course as completed
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompleteCourse(int enrollmentId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var enrollment = await _context.Enrollments
                .FirstOrDefaultAsync(e => e.Id == enrollmentId && e.UserId == userId);

            if (enrollment == null)
            {
                TempData["Error"] = "Inscription non trouvée.";
                return RedirectToAction(nameof(MyCourses));
            }

            if (enrollment.IsCompleted)
            {
                TempData["Info"] = "Ce cours est déjà marqué comme terminé.";
                return RedirectToAction(nameof(MyCourses));
            }

            var course = await _context.Courses.FindAsync(enrollment.CourseId);
            if (course == null)
            {
                TempData["Error"] = "Cours non trouvé.";
                return RedirectToAction(nameof(MyCourses));
            }

            enrollment.IsCompleted = true;
            enrollment.CompletionDate = DateTime.Now;

            var quizAttempts = await _context.QuizAttempts
                .Where(qa => qa.UserId == userId &&
                           qa.Quiz != null &&
                           qa.Quiz.CourseId == enrollment.CourseId)
                .ToListAsync();

            if (quizAttempts.Any())
            {
                var averageScore = (decimal)quizAttempts.Average(qa => qa.Score);
                enrollment.Grade = Math.Round(averageScore, 2);
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Félicitations! Vous avez terminé ce cours.";

            var allEnrollments = await _context.Enrollments
                .Where(e => e.UserId == userId)
                .ToListAsync();

            if (allEnrollments.All(e => e.IsCompleted) && allEnrollments.Count > 0)
            {
                TempData["CertificateInfo"] = $"Super! Vous avez terminé tous vos cours ({allEnrollments.Count}/{allEnrollments.Count}). Pensez à créer un certificat!";
            }

            return RedirectToAction(nameof(MyCourses));
        }
    }
}
