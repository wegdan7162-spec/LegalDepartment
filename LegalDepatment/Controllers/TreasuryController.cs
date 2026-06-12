using LegalDepatment.Classes;
using LegalDepatment.Models;
using LegalDepatment.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LegalDepatment.Controllers
{
    public class TreasuryController : Controller
    {
        private readonly ApplicationDbContext _db;
        public TreasuryController(ApplicationDbContext db) => _db = db;

        public IActionResult Index(string? search, string? branch)
        {
            var q = _db.Treasuries
                .Include(x => x.Branch)
                .Include(x => x.Court)
                .Include(x => x.Plaintiff)
                .Include(x => x.Bank)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(x =>
                    x.IncidentNumber.Contains(search) ||
                    (x.CheckNumber != null && x.CheckNumber.Contains(search)) ||
                    (x.LawsuitNumber != null && x.LawsuitNumber.Contains(search)) ||
                    (x.SpendingPermitNumber != null && x.SpendingPermitNumber.Contains(search)) ||
                    (x.Plaintiff != null && x.Plaintiff.PlaintiffName.Contains(search)) ||
                    (x.Bank != null && x.Bank.BankName.Contains(search)));

            if (!string.IsNullOrWhiteSpace(branch) && Guid.TryParse(branch, out var bId))
                q = q.Where(x => x.BranchId == bId);

            ViewBag.Search        = search;
            ViewBag.Branch        = branch;
            ViewBag.Total         = q.Count();
            ViewBag.TotalAmount   = _db.Treasuries.Sum(x => x.CheckAmount ?? 0);

            LoadDropdowns();
            return View(q.OrderByDescending(x => x.RegistrationDate).ToList());
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Save(Treasury model)
        {
            if (!ModelState.IsValid) { LoadDropdowns(); return View("Index", GetList()); }

            if (model.Id == Guid.Empty)
            {
                model.Id      = Guid.NewGuid();
                model.Created = DateTime.UtcNow;
                _db.Treasuries.Add(model);
                TempData["Success"] = "تمت الإضافة بنجاح.";
            }
            else
            {
                var e = _db.Treasuries.Find(model.Id);
                if (e == null) return NotFound();
                e.IncidentNumber       = model.IncidentNumber;
                e.BranchId             = model.BranchId;
                e.RegistrationDate     = model.RegistrationDate;
                e.CourtId              = model.CourtId;
                e.CheckNumber          = model.CheckNumber;
                e.PlaintiffId          = model.PlaintiffId;
                e.LawsuitNumber        = model.LawsuitNumber;
                e.BankId               = model.BankId;
                e.SpendingPermitNumber = model.SpendingPermitNumber;
                e.CheckAmount          = model.CheckAmount;
                e.Notes                = model.Notes;
                e.Modified             = DateTime.UtcNow;
                TempData["Success"] = "تم التعديل بنجاح.";
            }
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Delete(Guid id)
        {
            var e = _db.Treasuries.Find(id);
            if (e != null)
            {
                TrashHelper.Log(_db, TrashTypes.Treasury, e.IncidentNumber, User.Identity?.Name);
                _db.Treasuries.Remove(e); _db.SaveChanges(); TempData["Success"] = "تم الحذف بنجاح.";
            }
            return RedirectToAction(nameof(Index));
        }

        private void LoadDropdowns()
        {
            ViewBag.Branches    = new SelectList(_db.Branches.OrderBy(b => b.BranchName),         "Id", "BranchName");
            ViewBag.Courts      = new SelectList(_db.Courts.OrderBy(c => c.CourtName),             "Id", "CourtName");
            ViewBag.Plaintiffs  = new SelectList(_db.Plaintiffs.OrderBy(p => p.PlaintiffName),     "Id", "PlaintiffName");
            ViewBag.Banks       = new SelectList(_db.Banks.OrderBy(b => b.BankName),               "Id", "BankName");
        }

        private List<Treasury> GetList() =>
            _db.Treasuries
               .Include(x => x.Branch).Include(x => x.Court)
               .Include(x => x.Plaintiff).Include(x => x.Bank)
               .OrderByDescending(x => x.RegistrationDate).ToList();
    }
}
