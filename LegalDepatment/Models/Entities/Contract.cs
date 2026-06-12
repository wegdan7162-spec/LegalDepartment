using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace LegalDepatment.Models.Entities
{
    /// <summary>العقود (تحت الاستشارات)</summary>
    public class Contract : BaseEntity
    {
        /// <summary>رقم العقد</summary>
        public string ContractNumber { get; set; } = string.Empty;

        /// <summary>موضوع العقد</summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>تاريخ التسجيل</summary>
        public DateTime ContractDate { get; set; } = DateTime.UtcNow;

        // حقول قديمة — غير مستخدمة في الواجهة حالياً
        public DateTime? ExpiryDate { get; set; }
        public string? PartyA { get; set; }
        public string? PartyB { get; set; }
        public decimal? Value { get; set; }
        public string Status { get; set; } = "ساري";

        /// <summary>ملاحظة</summary>
        public string? Notes { get; set; }

        // ── العضو القانوني ──────────────────────────────────────
        public Guid? LegalMemberId { get; set; }
        [ValidateNever]
        public LegalMember? LegalMember { get; set; }
    }
}
