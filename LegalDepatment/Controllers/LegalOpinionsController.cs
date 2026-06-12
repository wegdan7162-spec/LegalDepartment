using LegalDepatment.Classes;
using LegalDepatment.Models;
using LegalDepatment.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace LegalDepatment.Controllers
{
    [ViewLayout("_LayoutDashboard")]
    public class LegalOpinionsController : Controller
    {
        private readonly ApplicationDbContext _db;
        public LegalOpinionsController(ApplicationDbContext db) => _db = db;

        public IActionResult Index(string? status, string? search)
        {
            var q = _db.LegalOpinions.AsQueryable();
            if (!string.IsNullOrWhiteSpace(status)) q = q.Where(x => x.Status == status);
            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(x => x.Subject.Contains(search) || x.OpinionNumber.Contains(search) ||
                                  (x.RequestingParty != null && x.RequestingParty.Contains(search)));
            ViewBag.StatusFilter = status;
            ViewBag.Search = search;
            return View(q.OrderByDescending(x => x.RequestDate).ToList());
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Create(string opinionNumber, string subject, string? requestingParty,
            DateTime requestDate, DateTime? opinionDate, string? preparedBy, string? content, string status)
        {
            if (!string.IsNullOrWhiteSpace(subject) && !string.IsNullOrWhiteSpace(opinionNumber))
            {
                _db.LegalOpinions.Add(new LegalOpinion
                {
                    Id = Guid.NewGuid(),
                    OpinionNumber = opinionNumber.Trim(),
                    Subject = subject.Trim(),
                    RequestingParty = requestingParty?.Trim(),
                    RequestDate = requestDate,
                    OpinionDate = opinionDate,
                    PreparedBy = preparedBy?.Trim(),
                    Content = content?.Trim(),
                    Status = status,
                    Created = DateTime.UtcNow
                });
                _db.SaveChanges();
                TempData["Success"] = "تم إضافة الرأي القانوني بنجاح.";
            }
            else { TempData["Error"] = "يرجى إدخال الرقم والموضوع."; }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Edit(Guid id, string opinionNumber, string subject, string? requestingParty,
            DateTime requestDate, DateTime? opinionDate, string? preparedBy, string? content, string status)
        {
            var e = _db.LegalOpinions.Find(id);
            if (e != null)
            {
                e.OpinionNumber = opinionNumber.Trim();
                e.Subject = subject.Trim();
                e.RequestingParty = requestingParty?.Trim();
                e.RequestDate = requestDate;
                e.OpinionDate = opinionDate;
                e.PreparedBy = preparedBy?.Trim();
                e.Content = content?.Trim();
                e.Status = status;
                e.Modified = DateTime.UtcNow;
                _db.SaveChanges();
                TempData["Success"] = "تم التعديل بنجاح.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Delete(Guid id)
        {
            var e = _db.LegalOpinions.Find(id);
            if (e != null) { TrashHelper.Log(_db, TrashTypes.LegalOpinion, e.Subject, User.Identity?.Name); _db.LegalOpinions.Remove(e); _db.SaveChanges(); TempData["Success"] = "تم الحذف بنجاح."; }
            return RedirectToAction(nameof(Index));
        }
    }
}
