using LegalDepatment.Classes;
using LegalDepatment.Models;
using LegalDepatment.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace LegalDepatment.Controllers
{
    public class PlaintiffsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PlaintiffsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var data = _context.Plaintiffs.OrderBy(p => p.PlaintiffName).ToList();
            return View(data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(string plaintiffName)
        {
            if (!string.IsNullOrWhiteSpace(plaintiffName))
            {
                _context.Plaintiffs.Add(new Plaintiff { Id = Guid.NewGuid(), PlaintiffName = plaintiffName.Trim() });
                _context.SaveChanges();
                TempData["Success"] = "تم إضافة المدعي بنجاح.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Guid id, string plaintiffName)
        {
            var plaintiff = _context.Plaintiffs.Find(id);
            if (plaintiff != null && !string.IsNullOrWhiteSpace(plaintiffName))
            {
                plaintiff.PlaintiffName = plaintiffName.Trim();
                plaintiff.Modified      = DateTime.UtcNow;
                _context.SaveChanges();
                TempData["Success"] = "تم تعديل المدعي بنجاح.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(Guid id)
        {
            var plaintiff = _context.Plaintiffs.Find(id);
            if (plaintiff != null)
            {
                TrashHelper.Log(_context, TrashTypes.Plaintiff, plaintiff.PlaintiffName, User.Identity?.Name);
                _context.Plaintiffs.Remove(plaintiff);
                _context.SaveChanges();
                TempData["Success"] = "تم حذف المدعي بنجاح.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
