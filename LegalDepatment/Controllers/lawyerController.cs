using LegalDepatment.Classes;
using Microsoft.AspNetCore.Mvc;
using LegalDepatment.Models;
using LegalDepatment.Models.Entities;

namespace LegalDepatment.Controllers
{
    public class LawyerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LawyerController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var data = _context.Lawyers.OrderBy(l => l.LawyerName).ToList();
            return View(data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(string lawyerName)
        {
            if (!string.IsNullOrWhiteSpace(lawyerName))
            {
                _context.Lawyers.Add(new Lawyer { Id = Guid.NewGuid(), LawyerName = lawyerName.Trim() });
                _context.SaveChanges();
                TempData["Success"] = "تم إضافة المحامي بنجاح.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Guid id, string lawyerName)
        {
            var lawyer = _context.Lawyers.Find(id);
            if (lawyer != null && !string.IsNullOrWhiteSpace(lawyerName))
            {
                lawyer.LawyerName = lawyerName.Trim();
                lawyer.Modified   = DateTime.UtcNow;
                _context.SaveChanges();
                TempData["Success"] = "تم تعديل المحامي بنجاح.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(Guid id)
        {
            var lawyer = _context.Lawyers.Find(id);
            if (lawyer != null)
            {
                TrashHelper.Log(_context, TrashTypes.Lawyer, lawyer.LawyerName, User.Identity?.Name);
                _context.Lawyers.Remove(lawyer);
                _context.SaveChanges();
                TempData["Success"] = "تم حذف المحامي بنجاح.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
