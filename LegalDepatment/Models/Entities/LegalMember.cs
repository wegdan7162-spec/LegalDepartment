using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LegalDepatment.Models.Entities
{
    /// <summary>العضو القانوني</summary>
    public class LegalMember : BaseEntity
    {
        [Required]
        [StringLength(100)]
        public string MemberName { get; set; } = string.Empty;

        [StringLength(20)]
        public string? PhoneNumber { get; set; }

        [StringLength(200)]
        public string? Specialization { get; set; }

        /// <summary>ربط بحساب المستخدم (اختياري)</summary>
        [ForeignKey("ApplicationUser")]
        public string? UserId { get; set; }

        [ValidateNever]
        public ApplicationUser? ApplicationUser { get; set; }

        /// <summary>أحكام لصالح الشركة</summary>
        public int CasesWon { get; set; } = 0;

        /// <summary>أحكام ضد الشركة</summary>
        public int CasesLost { get; set; } = 0;

        [ValidateNever]
        public ICollection<MemberCourtDivision> CourtDivisions { get; set; } = new List<MemberCourtDivision>();

        [ValidateNever]
        public ICollection<SessionAttendance> SessionAttendances { get; set; } = new List<SessionAttendance>();

        [NotMapped]
        public int TotalSessions => SessionAttendances?.Count ?? 0;
    }

    /// <summary>الدوائر القضائية التي يترافع أمامها العضو</summary>
    public class MemberCourtDivision : BaseEntity
    {
        [Required]
        [StringLength(150)]
        public string DivisionName { get; set; } = string.Empty;

        [ForeignKey("LegalMember")]
        public Guid LegalMemberId { get; set; }

        [ValidateNever]
        public LegalMember LegalMember { get; set; } = null!;
    }

    /// <summary>يومية حضور الجلسات</summary>
    public class SessionAttendance : BaseEntity
    {
        [Required]
        public DateTime SessionDate { get; set; } = DateTime.Today;

        [Required]
        public SessionType SessionType { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }

        [StringLength(200)]
        public string? CaseReference { get; set; }

        [ForeignKey("LegalMember")]
        public Guid LegalMemberId { get; set; }

        [ValidateNever]
        public LegalMember LegalMember { get; set; } = null!;
    }

    public enum SessionType
    {
        مرافعة  = 1,
        تأجيل   = 2,
        استئناف = 3,
        حكم     = 4,
        أخرى    = 5
    }
}
