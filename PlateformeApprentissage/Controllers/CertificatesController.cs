
using Microsoft.AspNetCore.Mvc;
using PlateformeApprentissage.Data;
using PlateformeApprentissage.Models;
using Microsoft.EntityFrameworkCore;

namespace PlateformeApprentissage.Controllers
{
    public class CertificatesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CertificatesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Certificates
        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var certificates = await _context.Certificates
                .Where(c => c.UserId == userId)
                .OrderByDescending(c => c.DateEmission)
                .ToListAsync();

            return View(certificates);
        }

        // GET: Certificates/Create
        public IActionResult Create()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            return View();
        }

        // POST: Certificates/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Certificate certificate)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            certificate.UserId = userId.Value;
            certificate.DateEmission = DateTime.Now;

            // Générer un numéro de certificat unique
            certificate.NumeroCertificat = $"CERT-{DateTime.Now:yyyyMMddHHmmss}-{new Random().Next(1000, 9999)}";

            _context.Certificates.Add(certificate);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Certificat créé avec succès!";
            return RedirectToAction(nameof(Index));
        }

        // GET: Certificates/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            if (id == null) return NotFound();

            var certificate = await _context.Certificates
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (certificate == null) return NotFound();

            return View(certificate);
        }

        // POST: Certificates/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var certificate = await _context.Certificates
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (certificate != null)
            {
                _context.Certificates.Remove(certificate);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Certificat supprimé avec succès!";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
