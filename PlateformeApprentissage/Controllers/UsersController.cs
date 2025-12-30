using Microsoft.AspNetCore.Mvc;
using PlateformeApprentissage.Data;
using PlateformeApprentissage.Models;
using Microsoft.EntityFrameworkCore;

namespace PlateformeApprentissage.Controllers
{
    public class UsersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Users (Admin only)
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

            var users = await _context.Users
                .OrderByDescending(u => u.DateInscription)
                .ToListAsync();

            return View(users);
        }

        // GET: Users/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Vérifier si l'utilisateur est Admin
            var currentUser = await _context.Users.FindAsync(userId);
            if (currentUser == null || currentUser.Role != "Admin")
            {
                TempData["Error"] = "Accès réservé aux administrateurs";
                return RedirectToAction("Index", "Home");
            }

            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // POST: Users/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, User user)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Vérifier si l'utilisateur est Admin
            var currentUser = await _context.Users.FindAsync(userId);
            if (currentUser == null || currentUser.Role != "Admin")
            {
                TempData["Error"] = "Accès réservé aux administrateurs";
                return RedirectToAction("Index", "Home");
            }

            if (id != user.Id)
            {
                return NotFound();
            }

            var existingUser = await _context.Users.FindAsync(id);
            if (existingUser == null)
            {
                return NotFound();
            }

            existingUser.Nom = user.Nom;
            existingUser.Email = user.Email;
            existingUser.Role = user.Role;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Utilisateur mis à jour avec succès!";
            return RedirectToAction(nameof(Index));
        }

        // GET: Users/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Vérifier si l'utilisateur est Admin
            var currentUser = await _context.Users.FindAsync(userId);
            if (currentUser == null || currentUser.Role != "Admin")
            {
                TempData["Error"] = "Accès réservé aux administrateurs";
                return RedirectToAction("Index", "Home");
            }

            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            // Empêcher la suppression de soi-même
            if (user.Id == userId)
            {
                TempData["Error"] = "Vous ne pouvez pas supprimer votre propre compte";
                return RedirectToAction(nameof(Index));
            }

            return View(user);
        }

        // POST: Users/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Vérifier si l'utilisateur est Admin
            var currentUser = await _context.Users.FindAsync(userId);
            if (currentUser == null || currentUser.Role != "Admin")
            {
                TempData["Error"] = "Accès réservé aux administrateurs";
                return RedirectToAction("Index", "Home");
            }

            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                // Empêcher la suppression de soi-même
                if (user.Id == userId)
                {
                    TempData["Error"] = "Vous ne pouvez pas supprimer votre propre compte";
                    return RedirectToAction(nameof(Index));
                }

                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Utilisateur supprimé avec succès!";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}