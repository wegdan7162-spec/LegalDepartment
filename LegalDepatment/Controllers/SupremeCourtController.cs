using LegalDepatment.Classes;
using LegalDepatment.Models;
using LegalDepatment.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LegalDepatment.Controllers
{
    public class SupremeCourtController : Controller
    {
        private readonly ApplicationDbContext _db;
        public SupremeCourtController(ApplicationDbContext db) => _db = db;

        public IActionResult Index(string? search, string? branch, string? status)
        {
            LoadDropdowns();
            ViewBag.Search = search;
            ViewBag.Branch = branch;
            ViewBag.Status = status;

            List<SupremeCourtCase> model;
            try
            {
                var q = _db.SupremeCourtCases
                    .Include(x => x.Branch).Include(x => x.Court).Include(x => x.PrivateLawyer)
                    .Include(x => x.Plaintiff).Include(x => x.Defendant)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(search))
                    q = q.Where(x => x.IncidentNumber.Contains(search) ||
                                     x.PlaintiffName.Contains(search) ||
                                     (x.CassationNumber != null && x.CassationNumber.Contains(search)));

                if (!string.IsNullOrWhiteSpace(branch) && Guid.TryParse(branch, out var bId))
                    q = q.Where(x => x.BranchId == bId);

                if (!string.IsNullOrWhiteSpace(status))
                    q = q.Where(x => x.Status == status);

                model = q.OrderByDescending(x => x.RegistrationDate).ToList();
                ViewBag.Total       = model.Count;
                ViewBag.ActiveCount = model.Count(x => x.Status == "نشطة");
                ViewBag.ClosedCount = model.Count(x => x.Status == "منتهية");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "خطأ في قاعدة البيانات: " + (ex.InnerException?.Message ?? ex.Message);
                model = new List<SupremeCourtCase>();
                ViewBag.Total = 0; ViewBag.ActiveCount = 0; ViewBag.ClosedCount = 0;
            }

            return View(model);
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Save(SupremeCourtCase model)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join(" | ", ModelState.Values
                    .SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                TempData["Error"] = "بيانات غير صحيحة: " + errors;
                return RedirectToAction(nameof(Index));
            }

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
                    _db.SupremeCourtCases.Add(model);
                    _db.SaveChanges();
                    TempData["Success"] = "تمت الإضافة بنجاح.";
                }
                else
                {
                    var e = _db.SupremeCourtCases.Find(model.Id);
                    if (e == null) return NotFound();
                    e.IncidentNumber       = model.IncidentNumber;
                    e.CassationNumber      = model.CassationNumber;
                    e.AppealCaseNumber     = model.AppealCaseNumber;
                    e.RegistrationDate     = model.RegistrationDate;
                    e.BranchId             = model.BranchId;
                    e.CourtId              = model.CourtId;
                    e.PrivateLawyerId      = model.PrivateLawyerId;
                    e.PlaintiffId          = model.PlaintiffId;
                    e.PlaintiffName        = model.PlaintiffName;
                    e.DefendantId          = model.DefendantId;
                    e.DefendantName        = model.DefendantName;
                    e.PrimaryLawsuitNumber = model.PrimaryLawsuitNumber;
                    e.CaseType             = model.CaseType;
                    e.ClaimAmount          = model.ClaimAmount;
                    e.JudgmentAmount       = model.JudgmentAmount;
                    e.NextHearingDate      = model.NextHearingDate;
                    e.LastHearingResult    = model.LastHearingResult;
                    e.VerdictType          = model.VerdictType;
                    e.Status               = model.Status;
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
            var e = _db.SupremeCourtCases.Find(id);
            if (e != null)
            {
                try
                {
                    TrashHelper.Log(_db, TrashTypes.SupremeCourt, e.IncidentNumber, User.Identity?.Name);
                    _db.SupremeCourtCases.Remove(e);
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
            ViewBag.Branches       = new SelectList(_db.Branches.OrderBy(b => b.BranchName),          "Id", "BranchName");
            ViewBag.Courts         = new SelectList(_db.Courts.OrderBy(c => c.CourtName),               "Id", "CourtName");
            ViewBag.PrivateLawyers = new SelectList(_db.PrivateLawyers.OrderBy(l => l.LawyerName),      "Id", "LawyerName");
            ViewBag.Plaintiffs     = new SelectList(_db.Plaintiffs.OrderBy(p => p.PlaintiffName),       "Id", "PlaintiffName");
            ViewBag.Defendants     = new SelectList(_db.Defendants.OrderBy(d => d.DefendantName),       "Id", "DefendantName");
        }
    }
}
