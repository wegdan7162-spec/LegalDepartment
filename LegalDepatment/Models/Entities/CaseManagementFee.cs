using System.ComponentModel.DataAnnotations.Schema;

namespace LegalDepatment.Models.Entities
{
    public class CaseManagementFee : BaseEntity
    {
        // ── بيانات القضية ─────────────────────────────────────────
        public string IncidentNumber { get; set; } = string.Empty;     // رقم الحادث
        public string? SettlementCommittee { get; set; }                // صادر لجنة التسوية
        public string? CaseStage { get; set; }                          // مراحل الدعوى
        public string PlaintiffName { get; set; } = string.Empty;       // اسم المدعي

        public Guid? BranchId { get; set; }                             // الفرع او الإدارة
        public Branch? Branch { get; set; }

        public string? Division { get; set; }                           // الدائرة

        public Guid? LegalMemberId { get; set; }
        public LegalMember? LegalMember { get; set; }

        // ── أرقام الدعاوي ─────────────────────────────────────────
        public string? CaseManagementFileNumber { get; set; }           // رقم ملف إدارة القضايا
        public string? PrimaryLawsuitNumber { get; set; }               // رقم الدعوى الابتدائية
        public string? AppealNumber { get; set; }                       // رقم الاستئناف
        public string? CassationNumber { get; set; }                    // رقم الطعن

        // ── التواريخ ──────────────────────────────────────────────
        public DateTime? LetterDate { get; set; }                       // تاريخ الرسالة
        public DateTime RegistrationDate { get; set; } = DateTime.Today; // تاريخ التسجيل

        // ── الأتعاب ───────────────────────────────────────────────
        public string? ExecutionStatus { get; set; }                    // التنفيذ

        [Column(TypeName = "decimal(18,3)")]
        public decimal? AppealFees { get; set; }                        // أتعاب الاستئنافي

        [Column(TypeName = "decimal(18,3)")]
        public decimal? SupremeFees { get; set; }                       // أتعاب العليا

        public string? Notes { get; set; }                              // ملاحظات
    }
}
