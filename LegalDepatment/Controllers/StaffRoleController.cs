using LegalDepatment.Classes;
using LegalDepatment.Models;
using LegalDepatment.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace LegalDepatment.Controllers
{
    public class StaffRoleController : Controller
    {
        private readonly ApplicationDbContext _db;
        public StaffRoleController(ApplicationDbContext db) => _db = db;

        public IActionResult Index()
            => View(_db.StaffRoles.OrderBy(x => x.RoleName).ToList());

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Create(string roleName, string? description)
        {
            if (!string.IsNullOrWhiteSpace(roleName))
            { _db.StaffRoles.Add(new StaffRole { Id = Guid.NewGuid(), RoleName = roleName.Trim(), Description = description?.Trim() }); _db.SaveChanges(); TempData["Success"] = "تم إضافة الدور بنجاح."; }
            else { TempData["Error"] = "اسم الدور مطلوب."; }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Edit(Guid id, string roleName, string? description)
        {
            var e = _db.StaffRoles.Find(id);
            if (e != null && !string.IsNullOrWhiteSpace(roleName))
            { e.RoleName = roleName.Trim(); e.Description = description?.Trim(); e.Modified = DateTime.UtcNow; _db.SaveChanges(); TempData["Success"] = "تم تعديل الدور بنجاح."; }
            else { TempData["Error"] = "تعذّر إجراء التعديل."; }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Delete(Guid id)
        {
            var e = _db.StaffRoles.Find(id);
            if (e != null) { TrashHelper.Log(_db, TrashTypes.StaffRole, e.RoleName, User.Identity?.Name); _db.StaffRoles.Remove(e); _db.SaveChanges(); TempData["Success"] = "تم حذف الدور بنجاح."; }
            else { TempData["Error"] = "لم يتم العثور على السجل."; }
            return RedirectToAction(nameof(Index));
        }
    }
}
