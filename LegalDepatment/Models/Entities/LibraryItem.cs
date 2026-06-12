using System.ComponentModel.DataAnnotations;

namespace LegalDepatment.Models.Entities
{
    /// <summary>المكتبة القانونية المؤرشفة — قوانين ومواد وقرارات وأحكام</summary>
    public class LibraryItem : BaseEntity
    {
        [Required, MaxLength(300)]
        public string Title { get; set; } = string.Empty;          // عنوان الوثيقة

        /// <summary>قانون | مادة قانونية | قرار | حكم | تعميم | أخرى</summary>
        [Required, MaxLength(50)]
        public string Category { get; set; } = "قانون";

        [MaxLength(100)]
        public string? ReferenceNumber { get; set; }                // رقم القانون/القرار

        [MaxLength(10)]
        public string? Year { get; set; }                           // سنة الإصدار

        [MaxLength(200)]
        public string? SourceName { get; set; }                     // الجهة المصدرة

        [MaxLength(1000)]
        public string? Notes { get; set; }                          // وصف / ملاحظات

        // ── الملف ───────────────────────────────────────────────
        [MaxLength(300)]
        public string OriginalName { get; set; } = string.Empty;
        [MaxLength(300)]
        public string StoredName { get; set; } = string.Empty;
        [MaxLength(150)]
        public string ContentType { get; set; } = string.Empty;
        public long FileSize { get; set; }

        // ── من رفعها ────────────────────────────────────────────
        [MaxLength(450)]
        public string? UploadedByUserId { get; set; }
        [MaxLength(200)]
        public string? UploadedByName { get; set; }

        public int DownloadCount { get; set; } = 0;
    }
}
