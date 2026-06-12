using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LegalDepatment.Models.Entities
{
    /// <summary>إذن المحكمة — دورة عمل رقمية كاملة</summary>
    public class CourtPermission : BaseEntity
    {
        // ── رقم الطلب ──────────────────────────────────────────
        [Required, MaxLength(30)]
        public string RequestNumber { get; set; } = string.Empty;   // CP-2026-00001

        // ── العضو القانوني ─────────────────────────────────────
        public Guid LegalMemberId { get; set; }
        [ValidateNever]
        public LegalMember LegalMember { get; set; } = null!;

        // ── الملف / القضية ──────────────────────────────────────
        /// <summary>رقم الملف — يُكتب يدوياً</summary>
        [Required, MaxLength(100)]
        public string FileNumber { get; set; } = string.Empty;

        /// <summary>ربط اختياري بقضية مسجلة (يتم تلقائياً لو تطابق الرقم)</summary>
        public Guid? LawsuitId { get; set; }
        [ValidateNever]
        public Lawsuit? Lawsuit { get; set; }

        // ── بيانات الجلسة ──────────────────────────────────────
        public Guid CourtId { get; set; }
        [ValidateNever]
        public Court Court { get; set; } = null!;

        [Required, MaxLength(200)]
        public string DivisionName { get; set; } = string.Empty;    // الدائرة

        public DateTime SessionDate { get; set; } = DateTime.Today;

        // ── سبب الإذن: جلسة | اطلاع | أخرى ─────────────────────
        [MaxLength(50)]
        public string PermitReason { get; set; } = "جلسة";

        /// <summary>تفاصيل السبب عند اختيار "أخرى"</summary>
        [MaxLength(500)]
        public string? ReasonDetails { get; set; }

        // ── آلة الحالة ─────────────────────────────────────────
        [MaxLength(50)]
        public string Status { get; set; } = "Draft";

        // ── اعتماد رئيس القسم ──────────────────────────────────
        [MaxLength(450)]
        public string? HeadReviewerId { get; set; }                 // FK → AspNetUsers
        [ValidateNever]
        public ApplicationUser? HeadReviewer { get; set; }
        public DateTime? HeadApprovedAt { get; set; }
        [MaxLength(500)]
        public string? HeadNotes { get; set; }

        // ── اعتماد مدير الإدارة ────────────────────────────────
        [MaxLength(450)]
        public string? ManagerReviewerId { get; set; }              // FK → AspNetUsers
        [ValidateNever]
        public ApplicationUser? ManagerReviewer { get; set; }
        public DateTime? ManagerApprovedAt { get; set; }
        [MaxLength(500)]
        public string? ManagerNotes { get; set; }

        // ── تكامل ساعة الخروج ──────────────────────────────────
        public Guid? AttendanceExitLogId { get; set; }
        [ValidateNever]
        public AttendanceExitLog? AttendanceExitLog { get; set; }

        // ── تقرير ما بعد الجلسة ────────────────────────────────
        public string? SessionReport { get; set; }                  // ما استجد
        public bool AttendanceConfirmed { get; set; } = false;
        public DateTime? NextSessionDate { get; set; }
        public DateTime? ReportSubmittedAt { get; set; }

        // ── معرف منشئ الطلب ────────────────────────────────────
        [MaxLength(450)]
        public string? CreatedByUserId { get; set; }
        [ValidateNever]
        public ApplicationUser? CreatedByUser { get; set; }

        // ── خصائص مساعدة ────────────────────────────────────────
        [NotMapped]
        public bool IsRejected => Status is "RejectedByHead" or "RejectedByManager";

        [NotMapped]
        public bool AwaitingReport =>
            Status == "ApprovedPending" && SessionDate.Date <= DateTime.Today;
    }

    /// <summary>سجل خروج العضو لحضور جلسة المحكمة</summary>
    public class AttendanceExitLog : BaseEntity
    {
        public Guid CourtPermissionId { get; set; }
        [ValidateNever]
        public CourtPermission CourtPermission { get; set; } = null!;

        public Guid LegalMemberId { get; set; }

        public DateTime ExitTime { get; set; } = DateTime.Now;
        public DateTime? ReturnTime { get; set; }

        [MaxLength(50)]
        public string Source { get; set; } = "CourtPermission";
    }

    /// <summary>عداد الجلسات لكل عضو في كل ملف</summary>
    public class MemberFileSession : BaseEntity
    {
        public Guid LegalMemberId { get; set; }
        [ValidateNever]
        public LegalMember LegalMember { get; set; } = null!;

        public Guid? LawsuitId { get; set; }
        [ValidateNever]
        public Lawsuit? Lawsuit { get; set; }

        public int SessionCount { get; set; } = 0;
        public DateTime? LastSession { get; set; }
    }
}
