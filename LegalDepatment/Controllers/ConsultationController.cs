using LegalDepatment.Classes;
using LegalDepatment.Models;
using LegalDepatment.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LegalDepatment.Controllers
{
    public class ConsultationController : Controller
    {
        private readonly ApplicationDbContext _db;
        public ConsultationController(ApplicationDbContext db) => _db = db;

        public IActionResult Index(string? status, string? search,
            Guid? departmentId, Guid? branchId, Guid? memberId)
        {
            var q = _db.Consultations
                .Include(x => x.Department)
                .Include(x => x.Branch)
                .Include(x => x.LegalMember)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status)) q = q.Where(x => x.Status == status);
            if (departmentId.HasValue) q = q.Where(x => x.DepartmentId == departmentId);
            if (branchId.HasValue)     q = q.Where(x => x.BranchId == branchId);
            if (memberId.HasValue)     q = q.Where(x => x.LegalMemberId == memberId);
            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(x => x.Subject.Contains(search) ||
                                 (x.Response != null && x.Response.Contains(search)));

            ViewBag.Filter = status;
            ViewBag.Search = search;
            ViewBag.DepartmentId = departmentId;
            ViewBag.BranchId = branchId;
            ViewBag.MemberId = memberId;
            PopulateDropdowns();

            return View(q.OrderByDescending(x => x.RequestDate).ToList());
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Create(DateTime requestDate, string subject, string status,
            Guid? departmentId, Guid? branchId, Guid? legalMemberId,
            DateTime? responseDate, string? response, string? notes)
        {
            if (!string.IsNullOrWhiteSpace(subject))
            {
                _db.Consultations.Add(new Consultation
                {
                    Id = Guid.NewGuid(),
                    RequestDate = requestDate,
                    Subject = subject.Trim(),
                    Status = status,
                    DepartmentId = departmentId,
                    BranchId = branchId,
                    LegalMemberId = legalMemberId,
                    ResponseDate = responseDate,
                    Response = response?.Trim(),
                    Notes = notes?.Trim()
                });
                _db.SaveChanges();
                TempData["Success"] = "تم تسجيل الرأي بنجاح.";
            }
            else { TempData["Error"] = "موضوع الرأي مطلوب."; }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Edit(Guid id, DateTime requestDate, string subject, string status,
            Guid? departmentId, Guid? branchId, Guid? legalMemberId,
            DateTime? responseDate, string? response, string? notes)
        {
            var e = _db.Consultations.Find(id);
            if (e != null && !string.IsNullOrWhiteSpace(subject))
            {
                e.RequestDate = requestDate;
                e.Subject = subject.Trim();
                e.Status = status;
                e.DepartmentId = departmentId;
                e.BranchId = branchId;
                e.LegalMemberId = legalMemberId;
                e.ResponseDate = responseDate;
                e.Response = response?.Trim();
                e.Notes = notes?.Trim();
                e.Modified = DateTime.UtcNow;
                _db.SaveChanges();
                TempData["Success"] = "تم التعديل بنجاح.";
            }
            else { TempData["Error"] = "تعذّر إجراء التعديل."; }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Delete(Guid id)
        {
            var e = _db.Consultations.Find(id);
            if (e != null)
            {
                TrashHelper.Log(_db, TrashTypes.Consultation, e.Subject ?? e.Id.ToString(), User.Identity?.Name);
                _db.Consultations.Remove(e); _db.SaveChanges(); TempData["Success"] = "تم حذف الرأي بنجاح.";
            }
            else { TempData["Error"] = "لم يتم العثور على السجل."; }
            return RedirectToAction(nameof(Index));
        }

        private void PopulateDropdowns()
        {
            ViewBag.Departments = _db.Departments.Where(d => d.State).OrderBy(d => d.Title).ToList();
            ViewBag.Branches    = _db.Branches.OrderBy(b => b.BranchName).ToList();
            ViewBag.Members     = _db.LegalMembers.OrderBy(m => m.MemberName).ToList();
        }
    }
}
