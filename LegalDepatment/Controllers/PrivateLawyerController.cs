using LegalDepatment.Classes;
using LegalDepatment.Models;
using LegalDepatment.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace LegalDepatment.Controllers
{
    /// <summary>إحصائيات ملفات المحامي الخاص</summary>
    public class PrivateLawyerStats
    {
        public int Total      { get; set; }
        public int Completed  { get; set; }
        public int InProgress { get; set; }
        public int Closed     { get; set; }
    }

    public class PrivateLawyerController : Controller
    {
        private readonly ApplicationDbContext _db;
        public PrivateLawyerController(ApplicationDbContext db) => _db = db;

        public IActionResult Index()
        {
            var lawyers = _db.PrivateLawyers.OrderBy(x => x.LawyerName).ToList();

            // إحصائيات الملفات لكل محامي
            var cases = _db.PrivateLawyerCases.ToList();

            var stats = lawyers.ToDictionary(l => l.Id, l =>
            {
                var lc = cases.Where(c => c.PrivateLawyerId == l.Id).ToList();
                return new PrivateLawyerStats
                {
                    Total      = lc.Count,
                    Completed  = lc.Count(c => c.CaseStatus == "محكوم"),
                    InProgress = lc.Count(c => c.CaseStatus == "مؤجل" || c.CaseStatus == "مستأنف"),
                    Closed     = lc.Count(c => c.CaseStatus == "مغلق"  || c.CaseStatus == "ملغي")
                };
            });

            ViewBag.CaseStats = stats;
            return View(lawyers);
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Create(string lawyerName, string? phone, string? specialization, string? licenseNumber, string? notes)
        {
            if (!string.IsNullOrWhiteSpace(lawyerName))
            {
                _db.PrivateLawyers.Add(new PrivateLawyer {
                    Id = Guid.NewGuid(), LawyerName = lawyerName.Trim(),
                    Phone = phone?.Trim(), Specialization = specialization?.Trim(),
                    LicenseNumber = licenseNumber?.Trim(), Notes = notes?.Trim()
                });
                _db.SaveChanges();
                TempData["Success"] = "تم إضافة المحامي الخاص بنجاح.";
            }
            else { TempData["Error"] = "اسم المحامي مطلوب."; }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Edit(Guid id, string lawyerName, string? phone, string? specialization, string? licenseNumber, string? notes)
        {
            var e = _db.PrivateLawyers.Find(id);
            if (e != null && !string.IsNullOrWhiteSpace(lawyerName))
            {
                e.LawyerName = lawyerName.Trim(); e.Phone = phone?.Trim();
                e.Specialization = specialization?.Trim(); e.LicenseNumber = licenseNumber?.Trim();
                e.Notes = notes?.Trim(); e.Modified = DateTime.UtcNow;
                _db.SaveChanges(); TempData["Success"] = "تم تعديل بيانات المحامي بنجاح.";
            }
            else { TempData["Error"] = "تعذّر إجراء التعديل."; }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Delete(Guid id)
        {
            var e = _db.PrivateLawyers.Find(id);
            if (e != null)
            {
                TrashHelper.Log(_db, TrashTypes.PrivateLawyer, e.LawyerName, User.Identity?.Name);
                _db.PrivateLawyers.Remove(e); _db.SaveChanges(); TempData["Success"] = "تم حذف المحامي بنجاح.";
            }
            else { TempData["Error"] = "لم يتم العثور على السجل."; }
            return RedirectToAction(nameof(Index));
        }
    }
}
