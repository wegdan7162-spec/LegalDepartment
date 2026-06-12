using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace LegalDepatment.Models.Entities
{
    /// <summary>الاستشارات / الآراء القانونية</summary>
    public class Consultation : BaseEntity
    {
        /// <summary>تاريخ إحالة الرأي</summary>
        public DateTime RequestDate { get; set; } = DateTime.Today;

        public string RequestingParty { get; set; } = string.Empty;

        /// <summary>موضوع الرأي</summary>
        public string Subject { get; set; } = string.Empty;

        /// <summary>قيد الدراسة / منجزة / مرفوضة</summary>
        public string Status { get; set; } = "قيد الدراسة";

        public string? AssignedTo { get; set; }

        /// <summary>تاريخ الرد على الرأي</summary>
        public DateTime? ResponseDate { get; set; }

        /// <summary>خلاصة الرأي</summary>
        public string? Response { get; set; }

        /// <summary>ملاحظة</summary>
        public string? Notes { get; set; }

        // ── الإدارة ─────────────────────────────────────────────
        public Guid? DepartmentId { get; set; }
        [ValidateNever]
        public Department? Department { get; set; }

        // ── الفرع ───────────────────────────────────────────────
        public Guid? BranchId { get; set; }
        [ValidateNever]
        public Branch? Branch { get; set; }

        // ── العضو القانوني ──────────────────────────────────────
        public Guid? LegalMemberId { get; set; }
        [ValidateNever]
        public LegalMember? LegalMember { get; set; }
    }
}
