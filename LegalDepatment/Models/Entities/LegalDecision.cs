using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace LegalDepatment.Models.Entities
{
    /// <summary>القرارات (تحت الاستشارات)</summary>
    public class LegalDecision : BaseEntity
    {
        /// <summary>رقم القرار</summary>
        public string DecisionNumber { get; set; } = string.Empty;

        /// <summary>موضوع القرار</summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>تاريخ التسجيل</summary>
        public DateTime DecisionDate { get; set; } = DateTime.UtcNow;

        public string? IssuedBy { get; set; }
        public string? Content { get; set; }
        public string Status { get; set; } = "نافذ";

        /// <summary>ملاحظة</summary>
        public string? Notes { get; set; }

        // ── العضو القانوني ──────────────────────────────────────
        public Guid? LegalMemberId { get; set; }
        [ValidateNever]
        public LegalMember? LegalMember { get; set; }
    }
}
