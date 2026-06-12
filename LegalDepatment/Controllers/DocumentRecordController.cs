using LegalDepatment.Classes;
using LegalDepatment.Models;
using LegalDepatment.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace LegalDepatment.Controllers
{
    public class DocumentRecordController : Controller
    {
        private readonly ApplicationDbContext _db;
        public DocumentRecordController(ApplicationDbContext db) => _db = db;

        public IActionResult Index(string? search, string? type)
        {
            var q = _db.DocumentRecords.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(x => x.Title.Contains(search) ||
                                 x.DocumentNumber.Contains(search) ||
                                 (x.IssuingAuthority != null && x.IssuingAuthority.Contains(search)));

            if (!string.IsNullOrWhiteSpace(type))
                q = q.Where(x => x.DocumentType == type);

            ViewBag.Search = search;
            ViewBag.Type   = type;
            ViewBag.Total  = q.Count();
            ViewBag.Types  = _db.DocumentRecords
                .Where(x => x.DocumentType != null && x.DocumentType != "")
                .Select(x => x.DocumentType!)
                .Distinct()
                .OrderBy(x => x)
                .ToList();

            return View(q.OrderByDescending(x => x.DocumentDate).ToList());
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Create(string documentNumber, DateTime documentDate, string title,
            string? documentType, string? issuingAuthority, string? notes)
        {
            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(documentNumber))
            {
                TempData["Error"] = "رقم الوثيقة والعنوان مطلوبان.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                _db.DocumentRecords.Add(new DocumentRecord
                {
                    Id               = Guid.NewGuid(),
                    DocumentNumber   = documentNumber.Trim(),
                    DocumentDate     = documentDate,
                    Title            = title.Trim(),
                    DocumentType     = documentType?.Trim(),
                    IssuingAuthority = issuingAuthority?.Trim(),
                    Notes            = notes?.Trim()
                });
                _db.SaveChanges();
                TempData["Success"] = "تم إضافة الوثيقة بنجاح.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "فشل الحفظ: " + (ex.InnerException?.Message ?? ex.Message);
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Edit(Guid id, string documentNumber, DateTime documentDate, string title,
            string? documentType, string? issuingAuthority, string? notes)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                TempData["Error"] = "العنوان مطلوب.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var e = _db.DocumentRecords.Find(id);
                if (e == null)
                {
                    TempData["Error"] = "لم يتم العثور على السجل.";
                    return RedirectToAction(nameof(Index));
                }
                e.DocumentNumber   = documentNumber.Trim();
                e.DocumentDate     = documentDate;
                e.Title            = title.Trim();
                e.DocumentType     = documentType?.Trim();
                e.IssuingAuthority = issuingAuthority?.Trim();
                e.Notes            = notes?.Trim();
                e.Modified         = DateTime.UtcNow;
                _db.SaveChanges();
                TempData["Success"] = "تم التعديل بنجاح.";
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
            var e = _db.DocumentRecords.Find(id);
            if (e != null)
            {
                try
                {
                    TrashHelper.Log(_db, TrashTypes.DocumentRecord,
                        e.Title ?? e.Id.ToString(), User.Identity?.Name);
                    _db.DocumentRecords.Remove(e);
                    _db.SaveChanges();
                    TempData["Success"] = "تم حذف الوثيقة بنجاح.";
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "فشل الحذف: " + (ex.InnerException?.Message ?? ex.Message);
                }
            }
            else
            {
                TempData["Error"] = "لم يتم العثور على السجل.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
