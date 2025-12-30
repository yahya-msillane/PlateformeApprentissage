using Microsoft.AspNetCore.Mvc;
using PlateformeApprentissage.Data;
using PlateformeApprentissage.Models;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;

namespace PlateformeApprentissage.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Register
        public IActionResult Register()
        {
            if (HttpContext.Session.GetInt32("UserId") != null)
            {
                var userId = HttpContext.Session.GetInt32("UserId");
                var user = _context.Users.Find(userId);
                return RedirectToRoleDashboard(user.Role);
            }
            return View();
        }

        // POST: Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(User user, string confirmPassword)
        {
            if (user.MotDePasse != confirmPassword)
            {
                ModelState.AddModelError("", "Les mots de passe ne correspondent pas");
                return View(user);
            }

            if (await _context.Users.AnyAsync(u => u.Email == user.Email))
            {
                ModelState.AddModelError("", "Cet email est déjà utilisé");
                return View(user);
            }

            user.MotDePasse = BCrypt.Net.BCrypt.HashPassword(user.MotDePasse);
            user.DateInscription = DateTime.Now;
            user.Role = "Student"; // Default role for new registrations

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Inscription réussie! Vous pouvez maintenant vous connecter.";
            return RedirectToAction("Login");
        }

        // GET: Login
        public IActionResult Login()
        {
            if (HttpContext.Session.GetInt32("UserId") != null)
            {
                var userId = HttpContext.Session.GetInt32("UserId");
                var user = _context.Users.Find(userId);
                return RedirectToRoleDashboard(user.Role);
            }
            return View();
        }

        // POST: Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string motDePasse)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user != null && BCrypt.Net.BCrypt.Verify(motDePasse, user.MotDePasse))
            {
                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("UserName", user.Nom);
                HttpContext.Session.SetString("UserEmail", user.Email);
                HttpContext.Session.SetString("UserRole", user.Role);

                return RedirectToRoleDashboard(user.Role);
            }

            ModelState.AddModelError("", "Email ou mot de passe incorrect");
            return View();
        }

        private IActionResult RedirectToRoleDashboard(string role)
        {
            return role switch
            {
                "Admin" => RedirectToAction("Index", "Dashboard"),
                "Student" => RedirectToAction("Index", "StudentDashboard"),
                _ => RedirectToAction("Index", "Home")
            };
        }

        // GET: Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}