using LegalDepatment.Classes;
using LegalDepatment.Models;
using LegalDepatment.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LegalDepatment.Controllers
{
    [ViewLayout("_LayoutDashboard")]
    public class ContractsController : Controller
    {
        private readonly ApplicationDbContext _db;
        public ContractsController(ApplicationDbContext db) => _db = db;

        public IActionResult Index(string? search, Guid? memberId)
        {
            var q = _db.Contracts
                .Include(x => x.LegalMember)
                .AsQueryable();

            if (memberId.HasValue) q = q.Where(x => x.LegalMemberId == memberId);
            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(x => x.Title.Contains(search) || x.ContractNumber.Contains(search));

            ViewBag.Search = search;
            ViewBag.MemberId = memberId;
            ViewBag.Members = _db.LegalMembers.OrderBy(m => m.MemberName).ToList();

            return View(q.OrderByDescending(x => x.ContractDate).ToList());
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Create(string contractNumber, string title, DateTime contractDate,
            Guid? legalMemberId, string? notes)
        {
            if (!string.IsNullOrWhiteSpace(title) && !string.IsNullOrWhiteSpace(contractNumber))
            {
                _db.Contracts.Add(new Contract
                {
                    Id = Guid.NewGuid(),
                    ContractNumber = contractNumber.Trim(),
                    Title = title.Trim(),
                    ContractDate = contractDate,
                    LegalMemberId = legalMemberId,
                    Notes = notes?.Trim(),
                    Created = DateTime.UtcNow
                });
                _db.SaveChanges();
                TempData["Success"] = "تم إضافة العقد بنجاح.";
            }
            else { TempData["Error"] = "يرجى إدخال رقم العقد وموضوعه."; }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Edit(Guid id, string contractNumber, string title, DateTime contractDate,
            Guid? legalMemberId, string? notes)
        {
            var e = _db.Contracts.Find(id);
            if (e != null)
            {
                e.ContractNumber = contractNumber.Trim();
                e.Title = title.Trim();
                e.ContractDate = contractDate;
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
            var e = _db.Contracts.Find(id);
            if (e != null)
            {
                TrashHelper.Log(_db, TrashTypes.Contract, $"{e.ContractNumber} - {e.Title}", User.Identity?.Name);
                _db.Contracts.Remove(e); _db.SaveChanges(); TempData["Success"] = "تم الحذف بنجاح.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
