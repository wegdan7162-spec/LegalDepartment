using LegalDepatment.Classes;
using LegalDepatment.Models;
using LegalDepatment.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LegalDepatment.Controllers
{
    public class AttachmentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        // Allowed extensions
        private static readonly string[] AllowedExtensions =
            { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx",
              ".jpg", ".jpeg", ".png", ".gif", ".bmp",
              ".txt", ".zip", ".rar" };

        // Max file size: 20 MB
        private const long MaxFileSize = 20 * 1024 * 1024;

        public AttachmentsController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // ----------------------------------------------------------------
        // POST: /Attachments/Upload
        // ----------------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(IFormFile file, string entityType, Guid entityId)
        {
            if (file == null || file.Length == 0)
                return Json(new { success = false, message = "لم يتم اختيار ملف." });

            if (file.Length > MaxFileSize)
                return Json(new { success = false, message = "حجم الملف يتجاوز الحد المسموح (20 ميجا)." });

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext))
                return Json(new { success = false, message = "نوع الملف غير مدعوم." });

            // Save to wwwroot/uploads/{entityType}/
            var folder = Path.Combine(_env.WebRootPath, "uploads", entityType);
            Directory.CreateDirectory(folder);

            var storedName = $"{Guid.NewGuid()}{ext}";
            var fullPath   = Path.Combine(folder, storedName);

            await using (var stream = new FileStream(fullPath, FileMode.Create))
                await file.CopyToAsync(stream);

            var attachment = new Attachment
            {
                EntityType         = entityType,
                EntityId           = entityId,
                OriginalName       = file.FileName,
                StoredName         = storedName,
                ContentType        = file.ContentType,
                FileSize           = file.Length,
                UploadedByUserId   = User.Identity?.Name,
                Created            = DateTime.UtcNow
            };

            _context.Attachments.Add(attachment);
            await _context.SaveChangesAsync();

            return Json(new
            {
                success      = true,
                id           = attachment.Id,
                originalName = attachment.OriginalName,
                fileSize     = FormatSize(attachment.FileSize),
                icon         = GetIcon(ext),
                created      = attachment.Created.ToLocalTime().ToString("dd-MM-yyyy")
            });
        }

        // ----------------------------------------------------------------
        // GET: /Attachments/Download/{id}
        // ----------------------------------------------------------------
        public async Task<IActionResult> Download(Guid id)
        {
            var att = await _context.Attachments.FindAsync(id);
            if (att == null) return NotFound();

            var folder   = Path.Combine(_env.WebRootPath, "uploads", att.EntityType);
            var fullPath = Path.Combine(folder, att.StoredName);

            if (!System.IO.File.Exists(fullPath)) return NotFound();

            var bytes = await System.IO.File.ReadAllBytesAsync(fullPath);
            return File(bytes, att.ContentType, att.OriginalName);
        }

        // ----------------------------------------------------------------
        // POST: /Attachments/Delete/{id}
        // ----------------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            var att = await _context.Attachments.FindAsync(id);
            if (att == null) return Json(new { success = false });

            var folder   = Path.Combine(_env.WebRootPath, "uploads", att.EntityType);
            var fullPath = Path.Combine(folder, att.StoredName);

            if (System.IO.File.Exists(fullPath))
                System.IO.File.Delete(fullPath);

            TrashHelper.Log(_context, TrashTypes.Attachment, $"{att.EntityType}: {att.OriginalName}", User.Identity?.Name);
            _context.Attachments.Remove(att);
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        // ----------------------------------------------------------------
        // Helpers
        // ----------------------------------------------------------------
        private static string FormatSize(long bytes)
        {
            if (bytes >= 1_048_576) return $"{bytes / 1_048_576.0:F1} MB";
            if (bytes >= 1_024)    return $"{bytes / 1_024.0:F0} KB";
            return $"{bytes} B";
        }

        private static string GetIcon(string ext) => ext switch
        {
            ".pdf"  => "bi-file-earmark-pdf text-danger",
            ".doc" or ".docx" => "bi-file-earmark-word text-primary",
            ".xls" or ".xlsx" => "bi-file-earmark-excel text-success",
            ".ppt" or ".pptx" => "bi-file-earmark-ppt text-warning",
            ".jpg" or ".jpeg" or ".png" or ".gif" or ".bmp" => "bi-file-earmark-image text-info",
            ".zip" or ".rar"  => "bi-file-earmark-zip text-secondary",
            _ => "bi-file-earmark text-muted"
        };
    }
}
