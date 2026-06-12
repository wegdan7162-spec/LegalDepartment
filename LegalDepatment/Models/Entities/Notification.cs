using System.ComponentModel.DataAnnotations;

namespace LegalDepatment.Models.Entities
{
    public enum NotificationType
    {
        NewCase             = 1,   // دعوى جديدة
        UpcomingSession     = 2,   // جلسة قادمة
        JudgmentIssued      = 3,   // حكم صدر
        NewAppeal           = 4,   // طعن جديد
        NewConsultation     = 5,   // استشارة جديدة
        ApprovalNeeded      = 6,   // موافقة مطلوبة
        MonthlyReport       = 7,   // تقرير شهري
        TreasuryCheck       = 8,   // صك خزينة
        UserActivity        = 9,   // حركة مستخدم
        SystemAlert         = 10,  // تنبيه نظام
        CourtPermReport     = 11,  // تقرير إذن محكمة معلق (Persistent)
    }

    public enum NotificationPriority
    {
        Normal   = 0,
        High     = 1,
        Critical = 2,
    }

    public class Notification : BaseEntity
    {
        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required, MaxLength(1000)]
        public string Message { get; set; } = string.Empty;

        public NotificationType Type { get; set; }

        public NotificationPriority Priority { get; set; } = NotificationPriority.Normal;

        /// <summary>
        /// أدوار مفصولة بفاصلة: Admin,LegalMember,DeptManager,GeneralManager,BoardChairman,Prog
        /// </summary>
        [MaxLength(500)]
        public string TargetRoles { get; set; } = string.Empty;

        /// <summary>رابط الكيان المرتبط (اختياري)</summary>
        [MaxLength(300)]
        public string? ActionUrl { get; set; }

        /// <summary>أيقونة bootstrap icons</summary>
        [MaxLength(80)]
        public string? Icon { get; set; }

        /// <summary>لون الأيقونة (CSS var أو hex)</summary>
        [MaxLength(50)]
        public string? IconColor { get; set; }

        public string? CreatedByUserId { get; set; }

        public bool IsActive { get; set; } = true;

        /// <summary>إشعار معلق لا يُغلق يدوياً — يُغلق تلقائياً عند اكتمال الإجراء</summary>
        public bool IsPersistent { get; set; } = false;

        /// <summary>معرف الكيان المرتبط (مثل CourtPermission.Id)</summary>
        public Guid? RefId { get; set; }

        // Nav
        public ICollection<NotificationUser> NotificationUsers { get; set; } = new List<NotificationUser>();
    }
}
