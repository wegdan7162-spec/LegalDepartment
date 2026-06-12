using LegalDepatment.Classes;
using LegalDepatment.Models;
using LegalDepatment.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LegalDepatment.Controllers
{
    [ViewLayout("_LayoutDashboard")]
    public class PrivateLawyerCasesController : Controller
    {
        private readonly ApplicationDbContext _db;
        public PrivateLawyerCasesController(ApplicationDbContext db) => _db = db;

        // GET: ملفات محامي محدد
        public IActionResult Index(Guid lawyerId, string? search, string? status, string? verdict, string? g)
        {
            var lawyer = _db.PrivateLawyers.Find(lawyerId);
            if (lawyer == null) return NotFound();

            var q = _db.PrivateLawyerCases
                       .Include(x => x.Court)
                       .Include(x => x.Branch)
                       .Include(x => x.LegalMember)
                       .Where(x => x.PrivateLawyerId == lawyerId)
                       .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(x => x.ClaimNumber.Contains(search) ||
                                 (x.PlaintiffName != null && x.PlaintiffName.Contains(search)) ||
                                 (x.Defendant != null && x.Defendant.Contains(search)));

            if (!string.IsNullOrWhiteSpace(status))
                q = q.Where(x => x.CaseStatus == status);

            // مجموعة الحالة (روابط الإجماليات من صفحة المحامين)
            // done = منجزة | progress = تحت الانجاز | closed = مغلقة
            if (!string.IsNullOrWhiteSpace(g))
                q = g switch
                {
                    "done"     => q.Where(x => x.CaseStatus == "محكوم"),
                    "progress" => q.Where(x => x.CaseStatus == "مؤجل" || x.CaseStatus == "مستأنف"),
                    "closed"   => q.Where(x => x.CaseStatus == "مغلق" || x.CaseStatus == "ملغي"),
                    _          => q
                };

            if (!string.IsNullOrWhiteSpace(verdict))
                q = q.Where(x => x.VerdictType == verdict);

            var all = _db.PrivateLawyerCases.Where(x => x.PrivateLawyerId == lawyerId);

            ViewBag.Lawyer      = lawyer;
            ViewBag.Search      = search;
            ViewBag.Status      = status;
            ViewBag.Verdict     = verdict;
            ViewBag.TotalAll    = all.Count();
            ViewBag.Completed   = all.Count(x => x.CaseStatus == "محكوم");
            ViewBag.InProgress  = all.Count(x => x.CaseStatus == "مؤجل" || x.CaseStatus == "مستأنف");
            ViewBag.Closed      = all.Count(x => x.CaseStatus == "مغلق" || x.CaseStatus == "ملغي");
            ViewBag.ForCompany  = all.Count(x => x.VerdictType == "لصالح الشركة");
            ViewBag.AgainstCompany = all.Count(x => x.VerdictType == "ضد الشركة");
            ViewBag.TotalJudgmentFor     = all.Where(x => x.VerdictType == "لصالح الشركة").Sum(x => x.JudgmentAmount ?? 0);
            ViewBag.TotalJudgmentAgainst = all.Where(x => x.VerdictType == "ضد الشركة").Sum(x => x.JudgmentAmount ?? 0);

            ViewBag.Courts     = new SelectList(_db.Courts.OrderBy(c => c.CourtName), "Id", "CourtName");
            ViewBag.Branches   = new SelectList(_db.Branches.OrderBy(b => b.BranchName), "Id", "BranchName");
            ViewBag.Members    = new SelectList(_db.LegalMembers.OrderBy(m => m.MemberName), "Id", "MemberName");
            ViewBag.Plaintiffs = new SelectList(_db.Plaintiffs.OrderBy(p => p.PlaintiffName), "PlaintiffName", "PlaintiffName");
            ViewBag.Divisions  = new SelectList(_db.LegalDivisions.OrderBy(d => d.DivisionName), "DivisionName", "DivisionName");
            ViewBag.Group      = g;

            return View(q.OrderByDescending(x => x.ReferralDate).ToList());
        }

        // POST: حفظ (إضافة أو تعديل)
        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Save(PrivateLawyerCase model)
        {
            if (model.Id == Guid.Empty)
            {
                model.Id      = Guid.NewGuid();
                model.Created = DateTime.UtcNow;
                _db.PrivateLawyerCases.Add(model);
                TempData["Success"] = "تمت إضافة الملف بنجاح.";
            }
            else
            {
                var e = _db.PrivateLawyerCases.Find(model.Id);
                if (e == null) return NotFound();
                e.ClaimNumber    = model.ClaimNumber;
                e.PlaintiffName  = model.PlaintiffName;
                e.Defendant      = model.Defendant;
                e.Division       = model.Division;
                e.CourtId        = model.CourtId;
                e.BranchId       = model.BranchId;
                e.LegalMemberId  = model.LegalMemberId;
                e.ReferralDate   = model.ReferralDate;
                e.CaseStatus     = model.CaseStatus;
                e.VerdictType    = model.VerdictType;
                e.JudgmentAmount = model.JudgmentAmount;
                e.JudgmentDate   = model.JudgmentDate;
                e.Notes          = model.Notes;
                e.Modified       = DateTime.UtcNow;
                TempData["Success"] = "تم تعديل الملف بنجاح.";
            }
            _db.SaveChanges();
            return RedirectToAction(nameof(Index), new { lawyerId = model.PrivateLawyerId });
        }

        // POST: حذف
        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Delete(Guid id, Guid lawyerId)
        {
            var e = _db.PrivateLawyerCases.Find(id);
            if (e != null) { _db.PrivateLawyerCases.Remove(e); _db.SaveChanges(); TempData["Success"] = "تم حذف الملف."; }
            return RedirectToAction(nameof(Index), new { lawyerId });
        }
    }
}
