using LegalDepatment.Classes;
using LegalDepatment.Models;
using LegalDepatment.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace LegalDepatment.Controllers
{
    [ViewLayout("_LayoutDashboard")]
    public class TrashController : Controller
    {
        private readonly ApplicationDbContext _db;
        public TrashController(ApplicationDbContext db) => _db = db;

        public IActionResult Index(string? entityType, string? search, string? groupFilter)
        {
            var all = _db.DeletedRecords.OrderByDescending(x => x.DeletedAt).ToList();

            var q = all.AsQueryable();

            // فلتر المجموعة
            if (!string.IsNullOrWhiteSpace(groupFilter) && TrashTypes.Groups.ContainsKey(groupFilter))
                q = q.Where(x => TrashTypes.Groups[groupFilter].Contains(x.EntityType));

            // فلتر النوع الفرعي
            if (!string.IsNullOrWhiteSpace(entityType))
                q = q.Where(x => x.EntityType == entityType);

            // بحث
            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(x => x.EntityName.Contains(search) ||
                                  (x.DeletedBy != null && x.DeletedBy.Contains(search)));

            var types = all.Select(x => x.EntityType).Distinct().OrderBy(x => x).ToList();
            ViewBag.TypeFilter   = entityType;
            ViewBag.Search       = search;
            ViewBag.GroupFilter  = groupFilter;
            ViewBag.EntityTypes  = types;
            ViewBag.AllRecords   = all;
            return View(q.ToList());
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Delete(Guid id)
        {
            var e = _db.DeletedRecords.Find(id);
            if (e != null) { _db.DeletedRecords.Remove(e); _db.SaveChanges(); TempData["Success"] = "تم حذف السجل نهائياً."; }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult EmptyAll()
        {
            _db.DeletedRecords.RemoveRange(_db.DeletedRecords);
            _db.SaveChanges();
            TempData["Success"] = "تم إفراغ سلة المحذوفات.";
            return RedirectToAction(nameof(Index));
        }
    }
}
