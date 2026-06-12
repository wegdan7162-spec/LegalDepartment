using System.ComponentModel.DataAnnotations.Schema;

namespace LegalDepatment.Models.Entities
{
    public class PrivateLawyerFee : BaseEntity
    {
        // ── بيانات الملف ──────────────────────────────────────
        public string IncidentNumber { get; set; } = string.Empty;   // رقم الحادث
        public string? FileNumber { get; set; }                        // رقم الملف

        public Guid? PrivateLawyerId { get; set; }
        public PrivateLawyer? PrivateLawyer { get; set; }

        public Guid? BranchId { get; set; }                           // الفرع
        public Branch? Branch { get; set; }

        public Guid? CourtId { get; set; }                            // الدائرة
        public Court? Court { get; set; }

        public Guid? LegalMemberId { get; set; }
        public LegalMember? LegalMember { get; set; }

        public string? ContractNumber { get; set; }                   // رقم العقد

        // ── حالة الملف ────────────────────────────────────────
        /// <summary>تحت التداول / مواجل / محكوم / مغلق</summary>
        public string? FileStatus { get; set; }

        // ── نتيجة الحكم ──────────────────────────────────────
        /// <summary>لصالح الشركة / ضد الشركة / تسوية</summary>
        public string? VerdictType { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? JudgmentAmount { get; set; }                  // قيمة الحكم

        // ── الأتعاب ──────────────────────────────────────────
        public DateTime FeeDate { get; set; } = DateTime.Today;
        public DateTime? PaymentDate { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal TotalFees { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal PaidAmount { get; set; }

        public string PaymentStatus { get; set; } = "غير مسدد";      // غير مسدد / مسدد جزئياً / مسدد بالكامل
        public string? PaymentMethod { get; set; }
        public string? Notes { get; set; }
    }
}
