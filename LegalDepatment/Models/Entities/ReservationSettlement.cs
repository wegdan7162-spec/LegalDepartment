using System.ComponentModel.DataAnnotations.Schema;

namespace LegalDepatment.Models.Entities
{
    public class ReservationSettlement : BaseEntity
    {
        public string IncidentNumber { get; set; } = string.Empty;
        public string ReserveeName { get; set; } = string.Empty;

        /// <summary>اسم الحاجز (جهة الحجز)</summary>
        public string? ReservationSource { get; set; }

        /// <summary>تاريخ التسجيل</summary>
        public DateTime RegistrationDate { get; set; } = DateTime.Today;

        public DateTime ReservationDate { get; set; } = DateTime.Today;
        public DateTime? SettlementDate { get; set; }

        public Guid? BranchId { get; set; }
        public Branch? Branch { get; set; }

        /// <summary>الإدارة</summary>
        public Guid? DepartmentId { get; set; }
        public Department? Department { get; set; }

        /// <summary>المحجوز لديه (المصرف)</summary>
        public Guid? BankId { get; set; }
        public Bank? Bank { get; set; }

        /// <summary>فرع المصرف</summary>
        public Guid? BankBranchId { get; set; }
        public BankBranch? BankBranch { get; set; }

        public Guid? LegalMemberId { get; set; }
        public LegalMember? LegalMember { get; set; }

        /// <summary>رقم الدعوى الابتدائية</summary>
        public string? PrimaryCaseNumber { get; set; }

        /// <summary>رقم الصك</summary>
        public string? CheckNumber { get; set; }

        /// <summary>طبيعة الدعوى</summary>
        public string? CaseNature { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? ReservationAmount { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? SettledAmount { get; set; }

        public string Status { get; set; } = "قيد المعالجة";
        public string? CourtOrderNumber { get; set; }
        public string? Notes { get; set; }
    }
}
