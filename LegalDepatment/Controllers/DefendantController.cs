using LegalDepatment.Classes;
using LegalDepatment.Models;
using LegalDepatment.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace LegalDepatment.Controllers
{
    public class DefendantController : Controller
    {
        private readonly ApplicationDbContext _db;
        public DefendantController(ApplicationDbContext db) => _db = db;

        public IActionResult Index()
            => View(_db.Defendants.OrderBy(x => x.DefendantName).ToList());

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Create(string defendantName)
        {
            if (!string.IsNullOrWhiteSpace(defendantName))
            { _db.Defendants.Add(new Defendant { Id = Guid.NewGuid(), DefendantName = defendantName.Trim() }); _db.SaveChanges(); TempData["Success"] = "تم الإضافة بنجاح."; }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Edit(Guid id, string defendantName)
        {
            var e = _db.Defendants.Find(id);
            if (e != null && !string.IsNullOrWhiteSpace(defendantName))
            { e.DefendantName = defendantName.Trim(); e.Modified = DateTime.UtcNow; _db.SaveChanges(); TempData["Success"] = "تم التعديل بنجاح."; }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Delete(Guid id)
        {
            var e = _db.Defendants.Find(id);
            if (e != null) { TrashHelper.Log(_db, TrashTypes.Defendant, e.DefendantName, User.Identity?.Name); _db.Defendants.Remove(e); _db.SaveChanges(); TempData["Success"] = "تم الحذف بنجاح."; }
            return RedirectToAction(nameof(Index));
        }
    }
}
