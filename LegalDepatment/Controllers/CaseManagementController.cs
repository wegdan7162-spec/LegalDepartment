using LegalDepatment.Classes;
using LegalDepatment.Models;
using LegalDepatment.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LegalDepatment.Controllers
{
    public class CaseManagementController : Controller
    {
        private readonly ApplicationDbContext _db;
        public CaseManagementController(ApplicationDbContext db) => _db = db;

        public IActionResult Index(string? search, string? branch, string? caseStage)
        {
            var q = _db.CaseManagementFees
                .Include(x => x.Branch).Include(x => x.LegalMember)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(x => x.IncidentNumber.Contains(search) ||
                                 x.PlaintiffName.Contains(search) ||
                                 (x.CaseManagementFileNumber != null && x.CaseManagementFileNumber.Contains(search)) ||
                                 (x.AppealNumber != null && x.AppealNumber.Contains(search)) ||
                                 (x.PrimaryLawsuitNumber != null && x.PrimaryLawsuitNumber.Contains(search)));

            if (!string.IsNullOrWhiteSpace(branch) && Guid.TryParse(branch, out var bId))
                q = q.Where(x => x.BranchId == bId);

            if (!string.IsNullOrWhiteSpace(caseStage))
                q = q.Where(x => x.CaseStage == caseStage);

            ViewBag.Search    = search;
            ViewBag.Branch    = branch;
            ViewBag.CaseStage = caseStage;
            ViewBag.Total     = q.Count();
            ViewBag.TotalAppealFees  = _db.CaseManagementFees.Sum(x => x.AppealFees ?? 0);
            ViewBag.TotalSupremeFees = _db.CaseManagementFees.Sum(x => x.SupremeFees ?? 0);
            LoadDropdowns();
            return View(q.OrderByDescending(x => x.RegistrationDate).ToList());
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Save(CaseManagementFee model)
        {
            if (!ModelState.IsValid) { LoadDropdowns(); return View("Index", GetList()); }

            if (model.Id == Guid.Empty)
            {
                model.Id      = Guid.NewGuid();
                model.Created = DateTime.UtcNow;
                _db.CaseManagementFees.Add(model);
                TempData["Success"] = "تمت الإضافة بنجاح.";
            }
            else
            {
                var e = _db.CaseManagementFees.Find(model.Id);
                if (e == null) return NotFound();
                e.IncidentNumber          = model.IncidentNumber;
                e.SettlementCommittee     = model.SettlementCommittee;
                e.CaseStage               = model.CaseStage;
                e.PlaintiffName           = model.PlaintiffName;
                e.BranchId                = model.BranchId;
                e.Division                = model.Division;
                e.LegalMemberId           = model.LegalMemberId;
                e.CaseManagementFileNumber = model.CaseManagementFileNumber;
                e.PrimaryLawsuitNumber    = model.PrimaryLawsuitNumber;
                e.AppealNumber            = model.AppealNumber;
                e.CassationNumber         = model.CassationNumber;
                e.LetterDate              = model.LetterDate;
                e.RegistrationDate        = model.RegistrationDate;
                e.ExecutionStatus         = model.ExecutionStatus;
                e.AppealFees              = model.AppealFees;
                e.SupremeFees             = model.SupremeFees;
                e.Notes                   = model.Notes;
                e.Modified                = DateTime.UtcNow;
                TempData["Success"] = "تم التعديل بنجاح.";
            }
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Delete(Guid id)
        {
            var e = _db.CaseManagementFees.Find(id);
            if (e != null)
            {
                TrashHelper.Log(_db, TrashTypes.CaseManagement, e.IncidentNumber, User.Identity?.Name);
                _db.CaseManagementFees.Remove(e); _db.SaveChanges(); TempData["Success"] = "تم الحذف بنجاح.";
            }
            return RedirectToAction(nameof(Index));
        }

        private void LoadDropdowns()
        {
            ViewBag.Branches     = new SelectList(_db.Branches.OrderBy(b => b.BranchName),    "Id", "BranchName");
            ViewBag.LegalMembers = new SelectList(_db.LegalMembers.OrderBy(m => m.MemberName), "Id", "MemberName");
            ViewBag.Plaintiffs   = _db.Plaintiffs.OrderBy(p => p.PlaintiffName).Select(p => p.PlaintiffName).ToList();
            ViewBag.Divisions    = _db.LegalDivisions.OrderBy(d => d.DivisionName).Select(d => d.DivisionName).ToList();
        }

        private List<CaseManagementFee> GetList() =>
            _db.CaseManagementFees.Include(x => x.Branch).Include(x => x.LegalMember)
               .OrderByDescending(x => x.RegistrationDate).ToList();
    }
}
