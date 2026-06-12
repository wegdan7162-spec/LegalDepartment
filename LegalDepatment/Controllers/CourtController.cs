using LegalDepatment.Classes;
using Microsoft.AspNetCore.Mvc;
using LegalDepatment.Models;
using LegalDepatment.Models.Entities;

namespace LegalDepatment.Controllers
{
    public class CourtController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CourtController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var data = _context.Courts.OrderBy(c => c.CourtName).ToList();
            return View(data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(string courtName)
        {
            if (!string.IsNullOrWhiteSpace(courtName))
            {
                _context.Courts.Add(new Court { Id = Guid.NewGuid(), CourtName = courtName.Trim() });
                _context.SaveChanges();
                TempData["Success"] = "تم إضافة المحكمة بنجاح.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Guid id, string courtName)
        {
            var court = _context.Courts.Find(id);
            if (court != null && !string.IsNullOrWhiteSpace(courtName))
            {
                court.CourtName = courtName.Trim();
                court.Modified  = DateTime.UtcNow;
                _context.SaveChanges();
                TempData["Success"] = "تم تعديل المحكمة بنجاح.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(Guid id)
        {
            var court = _context.Courts.Find(id);
            if (court != null)
            {
                TrashHelper.Log(_context, TrashTypes.Court, court.CourtName, User.Identity?.Name);
                _context.Courts.Remove(court);
                _context.SaveChanges();
                TempData["Success"] = "تم حذف المحكمة بنجاح.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
