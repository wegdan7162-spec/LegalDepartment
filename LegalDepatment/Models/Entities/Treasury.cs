using System.ComponentModel.DataAnnotations.Schema;

namespace LegalDepatment.Models.Entities
{
    /// <summary>منظومة الخزينة — صكوك ومدفوعات القسم القانوني</summary>
    public class Treasury : BaseEntity
    {
        public string IncidentNumber { get; set; } = string.Empty;   // رقم الحادث

        public Guid? BranchId { get; set; }                          // الفرع
        public Branch? Branch { get; set; }

        public DateTime RegistrationDate { get; set; } = DateTime.Today; // تاريخ التسجيل

        public Guid? CourtId { get; set; }                           // المحكمة
        public Court? Court { get; set; }

        public string? CheckNumber { get; set; }                     // رقم الصك

        public Guid? PlaintiffId { get; set; }                       // المستفيد
        public Plaintiff? Plaintiff { get; set; }

        public string? LawsuitNumber { get; set; }                   // رقم الدعوى

        public Guid? BankId { get; set; }                            // المصرف
        public Bank? Bank { get; set; }

        public string? SpendingPermitNumber { get; set; }            // رقم اذن الصرف

        [Column(TypeName = "decimal(18,3)")]
        public decimal? CheckAmount { get; set; }                    // قيمة الصك

        public string? Notes { get; set; }                           // ملاحظة
    }
}
