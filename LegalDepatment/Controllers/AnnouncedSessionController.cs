using LegalDepatment.Classes;
using LegalDepatment.Models;
using LegalDepatment.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LegalDepatment.Controllers
{
    public class AnnouncedSessionController : Controller
    {
        private readonly ApplicationDbContext _db;
        public AnnouncedSessionController(ApplicationDbContext db) => _db = db;

        public IActionResult Index(string? search, string? branch)
        {
            LoadDropdowns();
            ViewBag.Search = search;
            ViewBag.Branch = branch;

            List<AnnouncedSession> model;
            try
            {
                var q = _db.AnnouncedSessions
                    .Include(x => x.Branch).Include(x => x.Court).Include(x => x.LegalMember)
                    .Include(x => x.Plaintiff).Include(x => x.Defendant)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(search))
                    q = q.Where(x => x.IncidentNumber.Contains(search) ||
                                     x.PlaintiffName.Contains(search) ||
                                     (x.DefendantName != null && x.DefendantName.Contains(search)));

                if (!string.IsNullOrWhiteSpace(branch) && Guid.TryParse(branch, out var bId))
                    q = q.Where(x => x.BranchId == bId);

                model = q.OrderByDescending(x => x.RegistrationDate).ToList();
                ViewBag.Total = model.Count;
            }
            catch (Exception ex)
            {
                TempData["Error"] = "خطأ في قاعدة البيانات: " + (ex.InnerException?.Message ?? ex.Message)
                    + " — تأكد من تشغيل ملف AddPlaintiffDefendantFK.sql في SSMS.";
                model = new List<AnnouncedSession>();
                ViewBag.Total = 0;
            }

            return View(model);
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Save(AnnouncedSession model)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join(" | ", ModelState.Values
                    .SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                TempData["Error"] = "بيانات غير صحيحة: " + errors;
                return RedirectToAction(nameof(Index));
            }

            // ملء اسم المدعي والمدعى عليه من الجداول
            if (model.PlaintiffId.HasValue)
            {
                var p = _db.Plaintiffs.Find(model.PlaintiffId.Value);
                if (p != null) model.PlaintiffName = p.PlaintiffName;
            }
            if (model.DefendantId.HasValue)
            {
                var d = _db.Defendants.Find(model.DefendantId.Value);
                if (d != null) model.DefendantName = d.DefendantName;
            }

            try
            {
                if (model.Id == Guid.Empty)
                {
                    model.Id      = Guid.NewGuid();
                    model.Created = DateTime.UtcNow;
                    _db.AnnouncedSessions.Add(model);
                    _db.SaveChanges();
                    TempData["Success"] = "تمت الإضافة بنجاح.";
                }
                else
                {
                    var e = _db.AnnouncedSessions.Find(model.Id);
                    if (e == null) return NotFound();
                    e.IncidentNumber       = model.IncidentNumber;
                    e.BranchId             = model.BranchId;
                    e.PlaintiffId          = model.PlaintiffId;
                    e.PlaintiffName        = model.PlaintiffName;
                    e.DefendantId          = model.DefendantId;
                    e.DefendantName        = model.DefendantName;
                    e.CourtId              = model.CourtId;
                    e.LegalMemberId        = model.LegalMemberId;
                    e.PrimaryLawsuitNumber = model.PrimaryLawsuitNumber;
                    e.AppealNumber         = model.AppealNumber;
                    e.CassationNumber      = model.CassationNumber;
                    e.AnnouncementDate     = model.AnnouncementDate;
                    e.RegistrationDate     = model.RegistrationDate;
                    e.SessionType          = model.SessionType;
                    e.JudgmentAmount       = model.JudgmentAmount;
                    e.ActionTaken          = model.ActionTaken;
                    e.Notes                = model.Notes;
                    e.Modified             = DateTime.UtcNow;
                    _db.SaveChanges();
                    TempData["Success"] = "تم التعديل بنجاح.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "فشل الحفظ: " + (ex.InnerException?.Message ?? ex.Message);
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Delete(Guid id)
        {
            var e = _db.AnnouncedSessions.Find(id);
            if (e != null)
            {
                try
                {
                    TrashHelper.Log(_db, TrashTypes.AnnouncedSession,
                        e.IncidentNumber ?? e.Id.ToString(), User.Identity?.Name);
                    _db.AnnouncedSessions.Remove(e);
                    _db.SaveChanges();
                    TempData["Success"] = "تم الحذف بنجاح.";
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "فشل الحذف: " + (ex.InnerException?.Message ?? ex.Message);
                }
            }
            else { TempData["Error"] = "لم يتم العثور على السجل."; }
            return RedirectToAction(nameof(Index));
        }

        private void LoadDropdowns()
        {
            ViewBag.Branches      = new SelectList(_db.Branches.OrderBy(b => b.BranchName),       "Id", "BranchName");
            ViewBag.Courts        = new SelectList(_db.Courts.OrderBy(c => c.CourtName),           "Id", "CourtName");
            ViewBag.LegalMembers  = new SelectList(_db.LegalMembers.OrderBy(m => m.MemberName),    "Id", "MemberName");
            ViewBag.Plaintiffs    = new SelectList(_db.Plaintiffs.OrderBy(p => p.PlaintiffName),   "Id", "PlaintiffName");
            ViewBag.Defendants    = new SelectList(_db.Defendants.OrderBy(d => d.DefendantName),   "Id", "DefendantName");
        }
    }
}
