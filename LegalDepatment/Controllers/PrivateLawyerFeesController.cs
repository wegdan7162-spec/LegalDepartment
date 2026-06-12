using LegalDepatment.Classes;
using LegalDepatment.Models;
using LegalDepatment.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LegalDepatment.Controllers
{
    public class PrivateLawyerFeesController : Controller
    {
        private readonly ApplicationDbContext _db;
        public PrivateLawyerFeesController(ApplicationDbContext db) => _db = db;

        public IActionResult Index(string? search, string? branch, string? fileStatus, string? verdictType)
        {
            var q = _db.PrivateLawyerFees
                .Include(x => x.PrivateLawyer)
                .Include(x => x.Branch)
                .Include(x => x.Court)
                .Include(x => x.LegalMember)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(x => x.IncidentNumber.Contains(search) ||
                                 (x.FileNumber != null && x.FileNumber.Contains(search)) ||
                                 (x.PrivateLawyer != null && x.PrivateLawyer.LawyerName.Contains(search)) ||
                                 (x.ContractNumber != null && x.ContractNumber.Contains(search)));

            if (!string.IsNullOrWhiteSpace(branch) && Guid.TryParse(branch, out var bId))
                q = q.Where(x => x.BranchId == bId);

            if (!string.IsNullOrWhiteSpace(fileStatus))
                q = q.Where(x => x.FileStatus == fileStatus);

            if (!string.IsNullOrWhiteSpace(verdictType))
                q = q.Where(x => x.VerdictType == verdictType);

            var all = _db.PrivateLawyerFees;

            ViewBag.Search       = search;
            ViewBag.Branch       = branch;
            ViewBag.FileStatus   = fileStatus;
            ViewBag.VerdictType  = verdictType;
            ViewBag.Total        = q.Count();

            // إحصائيات حالة الملفات
            ViewBag.ActiveCount    = all.Count(x => x.FileStatus == "تحت التداول");
            ViewBag.AdjournedCount = all.Count(x => x.FileStatus == "مواجل");
            ViewBag.JudgedCount    = all.Count(x => x.FileStatus == "محكوم");
            ViewBag.ClosedCount    = all.Count(x => x.FileStatus == "مغلق");

            // إحصائيات الأحكام
            ViewBag.WinCount      = all.Count(x => x.VerdictType == "لصالح الشركة");
            ViewBag.LoseCount     = all.Count(x => x.VerdictType == "ضد الشركة");
            ViewBag.SettledCount  = all.Count(x => x.VerdictType == "تسوية");
            ViewBag.TotalWinAmt   = all.Where(x => x.VerdictType == "لصالح الشركة").Sum(x => x.JudgmentAmount ?? 0);
            ViewBag.TotalLoseAmt  = all.Where(x => x.VerdictType == "ضد الشركة").Sum(x => x.JudgmentAmount ?? 0);

            // إحصائيات الأتعاب
            ViewBag.TotalFees     = all.Sum(x => (decimal?)x.TotalFees) ?? 0;
            ViewBag.TotalPaid     = all.Sum(x => (decimal?)x.PaidAmount) ?? 0;
            ViewBag.TotalRemaining = (decimal)ViewBag.TotalFees - (decimal)ViewBag.TotalPaid;

            LoadDropdowns();
            return View(q.OrderByDescending(x => x.FeeDate).ToList());
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Save(PrivateLawyerFee model)
        {
            if (!ModelState.IsValid) { LoadDropdowns(); return View("Index", GetList()); }

            if (model.Id == Guid.Empty)
            {
                model.Id      = Guid.NewGuid();
                model.Created = DateTime.UtcNow;
                _db.PrivateLawyerFees.Add(model);
                TempData["Success"] = "تمت الإضافة بنجاح.";
            }
            else
            {
                var e = _db.PrivateLawyerFees.Find(model.Id);
                if (e == null) return NotFound();
                e.IncidentNumber  = model.IncidentNumber;
                e.FileNumber      = model.FileNumber;
                e.PrivateLawyerId = model.PrivateLawyerId;
                e.BranchId        = model.BranchId;
                e.CourtId         = model.CourtId;
                e.LegalMemberId   = model.LegalMemberId;
                e.ContractNumber  = model.ContractNumber;
                e.FileStatus      = model.FileStatus;
                e.VerdictType     = model.VerdictType;
                e.JudgmentAmount  = model.JudgmentAmount;
                e.FeeDate         = model.FeeDate;
                e.PaymentDate     = model.PaymentDate;
                e.TotalFees       = model.TotalFees;
                e.PaidAmount      = model.PaidAmount;
                e.PaymentStatus   = model.PaymentStatus;
                e.PaymentMethod   = model.PaymentMethod;
                e.Notes           = model.Notes;
                e.Modified        = DateTime.UtcNow;
                TempData["Success"] = "تم التعديل بنجاح.";
            }
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Delete(Guid id)
        {
            var e = _db.PrivateLawyerFees.Find(id);
            if (e != null)
            {
                TrashHelper.Log(_db, TrashTypes.PrivateLawyerFee, e.IncidentNumber, User.Identity?.Name);
                _db.PrivateLawyerFees.Remove(e); _db.SaveChanges(); TempData["Success"] = "تم الحذف بنجاح.";
            }
            return RedirectToAction(nameof(Index));
        }

        private void LoadDropdowns()
        {
            ViewBag.PrivateLawyers = new SelectList(_db.PrivateLawyers.OrderBy(p => p.LawyerName), "Id", "LawyerName");
            ViewBag.Branches       = new SelectList(_db.Branches.OrderBy(b => b.BranchName),       "Id", "BranchName");
            ViewBag.Courts         = new SelectList(_db.Courts.OrderBy(c => c.CourtName),           "Id", "CourtName");
            ViewBag.LegalMembers   = new SelectList(_db.LegalMembers.OrderBy(m => m.MemberName),    "Id", "MemberName");
        }

        private List<PrivateLawyerFee> GetList() =>
            _db.PrivateLawyerFees
               .Include(x => x.PrivateLawyer).Include(x => x.Branch)
               .Include(x => x.Court).Include(x => x.LegalMember)
               .OrderByDescending(x => x.FeeDate).ToList();
    }
}
