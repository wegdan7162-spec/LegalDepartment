using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LegalDepatment.Models.Entities
{
    /// <summary>سجل الصحائف المعلنة</summary>
    public class AnnouncedSession : BaseEntity
    {
        [Required]
        [Display(Name = "رقم الحادث")]
        public string IncidentNumber { get; set; } = string.Empty;

        [Display(Name = "الفرع")]
        public Guid? BranchId { get; set; }
        [ValidateNever] public Branch? Branch { get; set; }

        // ── المدعي ─────────────────────────────────────────────
        [Display(Name = "المدعي")]
        public Guid? PlaintiffId { get; set; }
        [ValidateNever] public Plaintiff? Plaintiff { get; set; }

        /// <summary>يُملأ تلقائياً من قائمة المدعين</summary>
        [ValidateNever]
        [Display(Name = "اسم المدعي")]
        public string PlaintiffName { get; set; } = string.Empty;

        // ── المدعى عليه ─────────────────────────────────────────
        [Display(Name = "المدعى عليه")]
        public Guid? DefendantId { get; set; }
        [ValidateNever] public Defendant? Defendant { get; set; }

        /// <summary>يُملأ تلقائياً من قائمة المدعى عليهم</summary>
        [ValidateNever]
        [Display(Name = "اسم المدعى عليه")]
        public string? DefendantName { get; set; }

        [Display(Name = "المحكمة")]
        public Guid? CourtId { get; set; }
        [ValidateNever] public Court? Court { get; set; }

        [Display(Name = "العضو القانوني")]
        public Guid? LegalMemberId { get; set; }
        [ValidateNever] public LegalMember? LegalMember { get; set; }

        [Display(Name = "رقم الدعوى الابتدائية")]
        public string? PrimaryLawsuitNumber { get; set; }

        [Display(Name = "رقم الاستئناف")]
        public string? AppealNumber { get; set; }

        [Display(Name = "رقم الطعن")]
        public string? CassationNumber { get; set; }

        [Display(Name = "تاريخ الإعلان")]
        public DateTime AnnouncementDate { get; set; } = DateTime.Today;

        [Display(Name = "تاريخ التسجيل")]
        public DateTime RegistrationDate { get; set; } = DateTime.Today;

        [Display(Name = "نوع الصحيفة المعلنة")]
        public string? SessionType { get; set; }

        [Display(Name = "قيمة الحكم")]
        [Column(TypeName = "decimal(18,3)")]
        public decimal? JudgmentAmount { get; set; }

        [Display(Name = "ماتم من إجراء")]
        public string? ActionTaken { get; set; }

        [Display(Name = "ملاحظات")]
        public string? Notes { get; set; }
    }
}
