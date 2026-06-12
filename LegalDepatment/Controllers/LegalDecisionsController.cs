using LegalDepatment.Classes;
using LegalDepatment.Models;
using LegalDepatment.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LegalDepatment.Controllers
{
    [ViewLayout("_LayoutDashboard")]
    public class LegalDecisionsController : Controller
    {
        private readonly ApplicationDbContext _db;
        public LegalDecisionsController(ApplicationDbContext db) => _db = db;

        public IActionResult Index(string? search, Guid? memberId)
        {
            var q = _db.LegalDecisions
                .Include(x => x.LegalMember)
                .AsQueryable();

            if (memberId.HasValue) q = q.Where(x => x.LegalMemberId == memberId);
            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(x => x.Title.Contains(search) || x.DecisionNumber.Contains(search));

            ViewBag.Search = search;
            ViewBag.MemberId = memberId;
            ViewBag.Members = _db.LegalMembers.OrderBy(m => m.MemberName).ToList();

            return View(q.OrderByDescending(x => x.DecisionDate).ToList());
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Create(string decisionNumber, string title, DateTime decisionDate,
            Guid? legalMemberId, string? notes)
        {
            if (!string.IsNullOrWhiteSpace(title) && !string.IsNullOrWhiteSpace(decisionNumber))
            {
                _db.LegalDecisions.Add(new LegalDecision
                {
                    Id = Guid.NewGuid(),
                    DecisionNumber = decisionNumber.Trim(),
                    Title = title.Trim(),
                    DecisionDate = decisionDate,
                    LegalMemberId = legalMemberId,
                    Notes = notes?.Trim(),
                    Created = DateTime.UtcNow
                });
                _db.SaveChanges();
                TempData["Success"] = "تم إضافة القرار بنجاح.";
            }
            else { TempData["Error"] = "يرجى إدخال رقم القرار وموضوعه."; }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Edit(Guid id, string decisionNumber, string title, DateTime decisionDate,
            Guid? legalMemberId, string? notes)
        {
            var e = _db.LegalDecisions.Find(id);
            if (e != null)
            {
                e.DecisionNumber = decisionNumber.Trim();
                e.Title = title.Trim();
                e.DecisionDate = decisionDate;
                e.LegalMemberId = legalMemberId;
                e.Notes = notes?.Trim();
                e.Modified = DateTime.UtcNow;
                _db.SaveChanges();
                TempData["Success"] = "تم التعديل بنجاح.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Delete(Guid id)
        {
            var e = _db.LegalDecisions.Find(id);
            if (e != null)
            {
                TrashHelper.Log(_db, TrashTypes.LegalDecision, $"{e.DecisionNumber} - {e.Title}", User.Identity?.Name);
                _db.LegalDecisions.Remove(e); _db.SaveChanges(); TempData["Success"] = "تم الحذف بنجاح.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
