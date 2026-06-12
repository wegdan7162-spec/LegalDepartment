using LegalDepatment.Classes;
using LegalDepatment.Models;
using LegalDepatment.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LegalDepatment.Controllers
{
    /// <summary>إدارة الإدارات (تظهر في السايدبار تحت الموارد البشرية)</summary>
    public class DepartmentsController : Controller
    {
        private readonly ApplicationDbContext _db;
        public DepartmentsController(ApplicationDbContext db) => _db = db;

        public IActionResult Index()
            => View(_db.Departments.OrderBy(x => x.Title).ToList());

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Create(string title, string? details)
        {
            if (!string.IsNullOrWhiteSpace(title))
            {
                _db.Departments.Add(new Department
                {
                    Id      = Guid.NewGuid(),
                    Title   = title.Trim(),
                    Details = string.IsNullOrWhiteSpace(details) ? title.Trim() : details.Trim()
                });
                _db.SaveChanges(); TempData["Success"] = "تمت الإضافة بنجاح.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Edit(Guid id, string title, string? details)
        {
            var e = _db.Departments.Find(id);
            if (e != null && !string.IsNullOrWhiteSpace(title))
            {
                e.Title    = title.Trim();
                e.Details  = string.IsNullOrWhiteSpace(details) ? title.Trim() : details.Trim();
                e.Modified = DateTime.UtcNow;
                _db.SaveChanges(); TempData["Success"] = "تم التعديل بنجاح.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Delete(Guid id)
        {
            var e = _db.Departments.Find(id);
            if (e != null)
            {
                try
                {
                    TrashHelper.Log(_db, TrashTypes.Department, e.Title, User.Identity?.Name);
                    _db.Departments.Remove(e); _db.SaveChanges();
                    TempData["Success"] = "تم الحذف بنجاح.";
                }
                catch (DbUpdateException)
                {
                    TempData["Error"] = "لا يمكن حذف الإدارة لأنها مستخدمة في سجلات موجودة.";
                }
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
