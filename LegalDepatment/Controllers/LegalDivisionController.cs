using LegalDepatment.Classes;
using LegalDepatment.Models;
using LegalDepatment.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace LegalDepatment.Controllers
{
    public class LegalDivisionController : Controller
    {
        private readonly ApplicationDbContext _db;
        public LegalDivisionController(ApplicationDbContext db) => _db = db;

        public IActionResult Index()
            => View(_db.LegalDivisions.OrderBy(x => x.DivisionName).ToList());

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Create(string divisionName)
        {
            if (!string.IsNullOrWhiteSpace(divisionName))
            { _db.LegalDivisions.Add(new LegalDivision { Id = Guid.NewGuid(), DivisionName = divisionName.Trim() }); _db.SaveChanges(); TempData["Success"] = "تم الإضافة بنجاح."; }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Edit(Guid id, string divisionName)
        {
            var e = _db.LegalDivisions.Find(id);
            if (e != null && !string.IsNullOrWhiteSpace(divisionName))
            { e.DivisionName = divisionName.Trim(); e.Modified = DateTime.UtcNow; _db.SaveChanges(); TempData["Success"] = "تم التعديل بنجاح."; }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Delete(Guid id)
        {
            var e = _db.LegalDivisions.Find(id);
            if (e != null) { TrashHelper.Log(_db, TrashTypes.LegalDivision, e.DivisionName, User.Identity?.Name); _db.LegalDivisions.Remove(e); _db.SaveChanges(); TempData["Success"] = "تم الحذف بنجاح."; }
            return RedirectToAction(nameof(Index));
        }
    }
}
