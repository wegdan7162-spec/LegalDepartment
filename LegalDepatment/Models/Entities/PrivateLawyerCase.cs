using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations.Schema;

namespace LegalDepatment.Models.Entities
{
    /// <summary>ملف محال إلى محامي خاص</summary>
    public class PrivateLawyerCase : BaseEntity
    {
        // ── المحامي ───────────────────────────────────────────
        public Guid PrivateLawyerId { get; set; }
        public PrivateLawyer? PrivateLawyer { get; set; }

        // ── بيانات الملف ──────────────────────────────────────
        public string  ClaimNumber   { get; set; } = string.Empty; // رقم الملف
        public string? PlaintiffName { get; set; }                  // اسم المدعي
        public string? Defendant     { get; set; }                  // المدعى عليه
        public string? Division      { get; set; }                  // اسم الدائرة
        public Guid?   CourtId       { get; set; }                  // المحكمة
        public Court?  Court         { get; set; }

        // ── الفرع ─────────────────────────────────────────────
        public Guid? BranchId { get; set; }
        [ValidateNever]
        public Branch? Branch { get; set; }

        // ── العضو القانوني الذي كان عنده الملف ────────────────
        public Guid? LegalMemberId { get; set; }
        [ValidateNever]
        public LegalMember? LegalMember { get; set; }

        public DateTime ReferralDate { get; set; } = DateTime.Today; // تاريخ إحالة الملف للمحامي

        // ── حالة الملف: محكوم | مؤجل | مستأنف | مغلق | ملغي ─
        public string? CaseStatus { get; set; }

        // ── نوع الحكم: لصالح الشركة | ضد الشركة | تحت الإجراء
        public string? VerdictType { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? JudgmentAmount { get; set; } // قيمة الحكم

        public DateTime? JudgmentDate { get; set; }  // تاريخ الحكم

        public string? Notes { get; set; }

        // ── حسابات مساعدة ────────────────────────────────────
        public bool IsCompleted => CaseStatus == "محكوم";
        public bool IsInProgress => CaseStatus == "مؤجل" || CaseStatus == "مستأنف";
        public bool IsClosed     => CaseStatus == "مغلق" || CaseStatus == "ملغي";
    }
}
