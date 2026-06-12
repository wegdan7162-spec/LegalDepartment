using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LegalDepatment.Models.Entities
{
    public class Lawsuit : BaseEntity
    {
        // ── تعريف الدعوى ──────────────────────────────────────────
        [Required]
        [Display(Name = "رقم الحادث")]
        public string IncidentNumber { get; set; } = string.Empty;

        [Display(Name = "رقم الدعوى")]
        public string? CaseNumber { get; set; }

        [Display(Name = "تاريخ القيد")]
        public DateTime RegistrationDate { get; set; } = DateTime.Today;

        [Display(Name = "سنة الدعوى")]
        public int CaseYear { get; set; } = DateTime.Today.Year;

        // ── الأطراف ───────────────────────────────────────────────
        [Display(Name = "المدعي")]
        public Guid? PlaintiffId { get; set; }
        public Plaintiff? Plaintiff { get; set; }

        [Display(Name = "المحامي")]
        public Guid? LawyerId { get; set; }
        public Lawyer? Lawyer { get; set; }

        [Display(Name = "العضو القانوني")]
        public Guid? LegalMemberId { get; set; }
        public LegalMember? LegalMember { get; set; }

        // ── التصنيف ───────────────────────────────────────────────
        [Display(Name = "الفرع")]
        public Guid? BranchId { get; set; }
        public Branch? Branch { get; set; }

        [Display(Name = "المحكمة")]
        public Guid? CourtId { get; set; }
        public Court? Court { get; set; }

        [Display(Name = "الدائرة القانونية")]
        public Guid? LegalDivisionId { get; set; }
        public LegalDivision? LegalDivision { get; set; }

        [Display(Name = "الجهة المعنية")]
        public Guid? ConcernedEntityId { get; set; }
        public ConcernedEntity? ConcernedEntity { get; set; }

        [Display(Name = "نوع الدعوى")]
        public string? CaseType { get; set; }   // إجباري / طبي / شؤون موظفين ...

        [Display(Name = "درجة التقاضي")]
        public string? CourtLevel { get; set; } // ابتدائي / استئناف / عليا

        [Display(Name = "حالة الدعوى")]
        public string Status { get; set; } = "نشطة";

        // ── المالية ───────────────────────────────────────────────
        [Display(Name = "قيمة المطالبة")]
        [Column(TypeName = "decimal(18,3)")]
        public decimal? ClaimAmount { get; set; }

        [Display(Name = "قيمة الحكم")]
        [Column(TypeName = "decimal(18,3)")]
        public decimal? JudgmentAmount { get; set; }

        // ── الجلسات ───────────────────────────────────────────────
        [Display(Name = "تاريخ الجلسة القادمة")]
        public DateTime? NextHearingDate { get; set; }

        [Display(Name = "نتيجة آخر جلسة")]
        public string? LastHearingResult { get; set; }

        // ── ملاحظات ───────────────────────────────────────────────
        [Display(Name = "ملاحظات")]
        public string? Notes { get; set; }
    }
}
