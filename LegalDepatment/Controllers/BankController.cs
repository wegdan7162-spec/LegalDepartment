using LegalDepatment.Classes;
using LegalDepatment.Models;
using LegalDepatment.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LegalDepatment.Controllers
{
    public class BankController : Controller
    {
        private readonly ApplicationDbContext _db;
        public BankController(ApplicationDbContext db) => _db = db;

        public IActionResult Index()
            => View(_db.Banks.Include(x => x.Branches).OrderBy(x => x.BankName).ToList());

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Create(string bankName, string? bankCode)
        {
            if (!string.IsNullOrWhiteSpace(bankName))
            { _db.Banks.Add(new Bank { Id = Guid.NewGuid(), BankName = bankName.Trim(), Code = bankCode?.Trim() }); _db.SaveChanges(); TempData["Success"] = "تم الإضافة بنجاح."; }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Edit(Guid id, string bankName, string? bankCode)
        {
            var e = _db.Banks.Find(id);
            if (e != null && !string.IsNullOrWhiteSpace(bankName))
            { e.BankName = bankName.Trim(); e.Code = bankCode?.Trim(); e.Modified = DateTime.UtcNow; _db.SaveChanges(); TempData["Success"] = "تم التعديل بنجاح."; }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Delete(Guid id)
        {
            var e = _db.Banks.Find(id);
            if (e != null) { TrashHelper.Log(_db, TrashTypes.Bank, e.BankName, User.Identity?.Name); _db.Banks.Remove(e); _db.SaveChanges(); TempData["Success"] = "تم الحذف بنجاح."; }
            return RedirectToAction(nameof(Index));
        }

        // ════════ فروع المصرف ════════

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult BranchCreate(Guid bankId, string branchName, string? branchCode)
        {
            if (_db.Banks.Any(b => b.Id == bankId) && !string.IsNullOrWhiteSpace(branchName))
            {
                _db.BankBranches.Add(new BankBranch { Id = Guid.NewGuid(), BankId = bankId, BranchName = branchName.Trim(), Code = branchCode?.Trim() });
                _db.SaveChanges(); TempData["Success"] = "تمت إضافة الفرع بنجاح.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult BranchEdit(Guid id, string branchName, string? branchCode)
        {
            var e = _db.BankBranches.Find(id);
            if (e != null && !string.IsNullOrWhiteSpace(branchName))
            { e.BranchName = branchName.Trim(); e.Code = branchCode?.Trim(); e.Modified = DateTime.UtcNow; _db.SaveChanges(); TempData["Success"] = "تم تعديل الفرع بنجاح."; }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult BranchDelete(Guid id)
        {
            var e = _db.BankBranches.Find(id);
            if (e != null) { TrashHelper.Log(_db, TrashTypes.Bank, $"فرع مصرف: {e.BranchName}", User.Identity?.Name); _db.BankBranches.Remove(e); _db.SaveChanges(); TempData["Success"] = "تم حذف الفرع بنجاح."; }
            return RedirectToAction(nameof(Index));
        }
    }
}
