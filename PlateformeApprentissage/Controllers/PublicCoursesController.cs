using Microsoft.AspNetCore.Mvc;
using PlateformeApprentissage.Data;
using Microsoft.EntityFrameworkCore;

namespace PlateformeApprentissage.Controllers
{
    public class PublicCoursesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PublicCoursesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Liste des cours publics
        public async Task<IActionResult> Index()
        {
            var courses = await _context.Courses
                .Include(c => c.User) // Inclure l'utilisateur
                .Include(c => c.Quizzes) // Inclure les quizzes pour compter
                .OrderByDescending(c => c.DateCreation)
                .ToListAsync();

            return View(courses);
        }

        // GET: Détails d'un cours public
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var course = await _context.Courses
                .Include(c => c.User) // Inclure l'utilisateur
                .Include(c => c.Quizzes) // Inclure les quizzes
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course == null)
            {
                return NotFound();
            }

            return View(course);
        }
    }
}