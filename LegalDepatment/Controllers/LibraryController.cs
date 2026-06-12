using LegalDepatment.Classes;
using LegalDepatment.Models;
using LegalDepatment.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LegalDepatment.Controllers
{
    /// <summary>المكتبة القانونية — بحث في المصادر الرسمية وأرشيف وثائق الإدارة</summary>
    [ViewLayout("_LayoutDashboard")]
    public class LibraryController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _env;

        private static readonly string[] AllowedExtensions =
            { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx",
              ".jpg", ".jpeg", ".png", ".txt", ".zip", ".rar" };

        private const long MaxFileSize = 50 * 1024 * 1024; // 50 MB

        /// <summary>النطاقات الرسمية المسموح الاستيراد منها</summary>
        private static readonly string[] TrustedDomains =
            { "aladel.gov.ly", "parliament.ly", "supremecourt.gov.ly", "alolya.gov.ly" };

        private static readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(90) };

        public static readonly string[] Categories =
            { "قانون", "مادة قانونية", "قرار", "حكم", "تعميم",
              "لائحة داخلية", "قرار داخلي", "تعميم داخلي", "أخرى" };

        public LibraryController(ApplicationDbContext db,
            UserManager<ApplicationUser> userManager, IWebHostEnvironment env)
        {
            _db = db;
            _userManager = userManager;
            _env = env;
        }

        // ─────────────────────────────────────────────────────────────
        // GET: المكتبة + البحث
        // ─────────────────────────────────────────────────────────────
        public async Task<IActionResult> Index(string? search, string? category, string? year, string? scope)
        {
            var q = _db.LibraryItems.AsQueryable();

            // التبويب: تشريعات الدولة / وثائق الشركة
            if (scope == "internal")
                q = q.Where(x => x.Category.Contains("داخلي"));
            else if (scope == "state")
                q = q.Where(x => !x.Category.Contains("داخلي"));

            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(x => x.Title.Contains(search) ||
                                 (x.ReferenceNumber != null && x.ReferenceNumber.Contains(search)) ||
                                 (x.SourceName != null && x.SourceName.Contains(search)) ||
                                 (x.Notes != null && x.Notes.Contains(search)));

            if (!string.IsNullOrWhiteSpace(category))
                q = q.Where(x => x.Category == category);

            if (!string.IsNullOrWhiteSpace(year))
                q = q.Where(x => x.Year == year);

            ViewBag.Search   = search;
            ViewBag.Category = category;
            ViewBag.Year     = year;
            ViewBag.Scope    = scope ?? "all";
            ViewBag.StateCount    = await _db.LibraryItems.CountAsync(x => !x.Category.Contains("داخلي"));
            ViewBag.InternalCount = await _db.LibraryItems.CountAsync(x => x.Category.Contains("داخلي"));
            ViewBag.Years    = await _db.LibraryItems
                .Where(x => x.Year != null)
                .Select(x => x.Year!)
                .Distinct()
                .OrderByDescending(x => x)
                .ToListAsync();
            ViewBag.TotalCount = await _db.LibraryItems.CountAsync();

            return View(await q.OrderByDescending(x => x.Created).ToListAsync());
        }

        // ─────────────────────────────────────────────────────────────
        // POST: رفع وثيقة جديدة
        // ─────────────────────────────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(IFormFile file, string title, string category,
            string? referenceNumber, string? year, string? sourceName, string? notes)
        {
            if (file == null || file.Length == 0)
            { TempData["Error"] = "يرجى اختيار ملف."; return RedirectToAction(nameof(Index)); }

            if (file.Length > MaxFileSize)
            { TempData["Error"] = "حجم الملف يتجاوز الحد المسموح (50 ميجا)."; return RedirectToAction(nameof(Index)); }

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext))
            { TempData["Error"] = "نوع الملف غير مدعوم."; return RedirectToAction(nameof(Index)); }

            if (string.IsNullOrWhiteSpace(title))
            { TempData["Error"] = "عنوان الوثيقة مطلوب."; return RedirectToAction(nameof(Index)); }

            var folder = Path.Combine(_env.WebRootPath, "uploads", "Library");
            Directory.CreateDirectory(folder);

            var storedName = $"{Guid.NewGuid()}{ext}";
            await using (var stream = new FileStream(Path.Combine(folder, storedName), FileMode.Create))
                await file.CopyToAsync(stream);

            var user = await _userManager.GetUserAsync(User);

            _db.LibraryItems.Add(new LibraryItem
            {
                Id               = Guid.NewGuid(),
                Title            = title.Trim(),
                Category         = Categories.Contains(category) ? category : "أخرى",
                ReferenceNumber  = referenceNumber?.Trim(),
                Year             = year?.Trim(),
                SourceName       = sourceName?.Trim(),
                Notes            = notes?.Trim(),
                OriginalName     = file.FileName,
                StoredName       = storedName,
                ContentType      = file.ContentType,
                FileSize         = file.Length,
                UploadedByUserId = user?.Id,
                UploadedByName   = user?.FullName ?? user?.Email,
                Created          = DateTime.UtcNow
            });
            await _db.SaveChangesAsync();

            TempData["Success"] = "تمت إضافة الوثيقة للمكتبة بنجاح.";
            return RedirectToAction(nameof(Index));
        }

        // ─────────────────────────────────────────────────────────────
        // POST: استيراد وثيقة من رابط موقع رسمي وتخزينها داخل المنظومة
        // ─────────────────────────────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ImportFromUrl(string url, string title, string category,
            string? referenceNumber, string? year, string? sourceName, string? notes)
        {
            if (string.IsNullOrWhiteSpace(title))
            { TempData["Error"] = "عنوان الوثيقة مطلوب."; return RedirectToAction(nameof(Index)); }

            if (!Uri.TryCreate(url?.Trim(), UriKind.Absolute, out var uri) ||
                (uri.Scheme != "https" && uri.Scheme != "http"))
            { TempData["Error"] = "الرابط غير صالح."; return RedirectToAction(nameof(Index)); }

            // قبول الروابط من المواقع الرسمية المعتمدة فقط
            if (!TrustedDomains.Any(d => uri.Host == d || uri.Host.EndsWith("." + d)))
            {
                TempData["Error"] = "الاستيراد مسموح فقط من المواقع الرسمية المعتمدة " +
                                    "(وزارة العدل، مجلس النواب، المحكمة العليا).";
                return RedirectToAction(nameof(Index));
            }

            byte[] data;
            string contentType;
            try
            {
                using var resp = await _http.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead);
                if (!resp.IsSuccessStatusCode)
                { TempData["Error"] = $"تعذّر تحميل الملف من الموقع (HTTP {(int)resp.StatusCode})."; return RedirectToAction(nameof(Index)); }

                if (resp.Content.Headers.ContentLength is > MaxFileSize)
                { TempData["Error"] = "حجم الملف يتجاوز الحد المسموح (50 ميجا)."; return RedirectToAction(nameof(Index)); }

                contentType = resp.Content.Headers.ContentType?.MediaType ?? "application/octet-stream";
                data = await resp.Content.ReadAsByteArrayAsync();
                if (data.Length > MaxFileSize)
                { TempData["Error"] = "حجم الملف يتجاوز الحد المسموح (50 ميجا)."; return RedirectToAction(nameof(Index)); }
            }
            catch
            {
                TempData["Error"] = "تعذّر الوصول للموقع — قد يكون الموقع متوقفاً حالياً، حاولي لاحقاً.";
                return RedirectToAction(nameof(Index));
            }

            // تحديد الامتداد من الرابط أو نوع المحتوى
            var ext = Path.GetExtension(uri.AbsolutePath).ToLowerInvariant();
            if (string.IsNullOrEmpty(ext) || !AllowedExtensions.Contains(ext))
                ext = contentType switch
                {
                    "application/pdf" => ".pdf",
                    "application/msword" => ".doc",
                    "application/vnd.openxmlformats-officedocument.wordprocessingml.document" => ".docx",
                    "image/jpeg" => ".jpg",
                    "image/png" => ".png",
                    _ => ".pdf"
                };

            var folder = Path.Combine(_env.WebRootPath, "uploads", "Library");
            Directory.CreateDirectory(folder);
            var storedName = $"{Guid.NewGuid()}{ext}";
            await System.IO.File.WriteAllBytesAsync(Path.Combine(folder, storedName), data);

            var originalName = Path.GetFileName(Uri.UnescapeDataString(uri.AbsolutePath));
            if (string.IsNullOrWhiteSpace(originalName) || !originalName.Contains('.'))
                originalName = $"{title.Trim()}{ext}";

            var user = await _userManager.GetUserAsync(User);
            _db.LibraryItems.Add(new LibraryItem
            {
                Id               = Guid.NewGuid(),
                Title            = title.Trim(),
                Category         = Categories.Contains(category) ? category : "أخرى",
                ReferenceNumber  = referenceNumber?.Trim(),
                Year             = year?.Trim(),
                SourceName       = string.IsNullOrWhiteSpace(sourceName) ? uri.Host : sourceName.Trim(),
                Notes            = (notes?.Trim() ?? "") + $" [مستورد من: {uri.Host}]",
                OriginalName     = originalName,
                StoredName       = storedName,
                ContentType      = contentType,
                FileSize         = data.Length,
                UploadedByUserId = user?.Id,
                UploadedByName   = user?.FullName ?? user?.Email,
                Created          = DateTime.UtcNow
            });
            await _db.SaveChangesAsync();

            TempData["Success"] = "تم استيراد الوثيقة من الموقع الرسمي وتخزينها في مكتبة المنظومة.";
            return RedirectToAction(nameof(Index));
        }

        // ─────────────────────────────────────────────────────────────
        // GET: عرض الوثيقة داخل المنظومة (بدون تنزيل)
        // ─────────────────────────────────────────────────────────────
        public async Task<IActionResult> Preview(Guid id)
        {
            var item = await _db.LibraryItems.FindAsync(id);
            if (item == null) return NotFound();

            var path = Path.Combine(_env.WebRootPath, "uploads", "Library", item.StoredName);
            if (!System.IO.File.Exists(path)) return NotFound();

            // بدون fileDownloadName → يعرض داخل المتصفح (inline)
            return PhysicalFile(path,
                string.IsNullOrEmpty(item.ContentType) ? "application/pdf" : item.ContentType);
        }

        // ─────────────────────────────────────────────────────────────
        // GET: تحميل وثيقة
        // ─────────────────────────────────────────────────────────────
        public async Task<IActionResult> Download(Guid id)
        {
            var item = await _db.LibraryItems.FindAsync(id);
            if (item == null) return NotFound();

            var path = Path.Combine(_env.WebRootPath, "uploads", "Library", item.StoredName);
            if (!System.IO.File.Exists(path)) return NotFound();

            item.DownloadCount++;
            await _db.SaveChangesAsync();

            return PhysicalFile(path,
                string.IsNullOrEmpty(item.ContentType) ? "application/octet-stream" : item.ContentType,
                item.OriginalName);
        }

        // ─────────────────────────────────────────────────────────────
        // POST: حذف وثيقة (رافعها أو المدراء)
        // ─────────────────────────────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            var item = await _db.LibraryItems.FindAsync(id);
            if (item == null) return NotFound();

            var user  = await _userManager.GetUserAsync(User);
            var roles = user != null ? await _userManager.GetRolesAsync(user) : new List<string>();
            bool isManager = roles.Contains(AppRoles.SuperAdmin) || roles.Contains(AppRoles.Admin) ||
                             roles.Contains(AppRoles.DepartmentHead) ||
                             roles.Contains(AppRoles.AdministrationManager) ||
                             roles.Contains(AppRoles.GeneralManager) || roles.Contains(AppRoles.Prog);

            if (!isManager && item.UploadedByUserId != user?.Id)
            { TempData["Error"] = "لا تملك صلاحية حذف هذه الوثيقة."; return RedirectToAction(nameof(Index)); }

            var path = Path.Combine(_env.WebRootPath, "uploads", "Library", item.StoredName);
            if (System.IO.File.Exists(path)) System.IO.File.Delete(path);

            TrashHelper.Log(_db, TrashTypes.LibraryItem, $"{item.Category}: {item.Title}", User.Identity?.Name);
            _db.LibraryItems.Remove(item);
            await _db.SaveChangesAsync();

            TempData["Success"] = "تم حذف الوثيقة.";
            return RedirectToAction(nameof(Index));
        }
    }
}
