using LegalDepatment.Models.Entities;

namespace LegalDepatment.Services
{
    public class NotificationDto
    {
        public Guid   Id          { get; set; }
        public string Title       { get; set; } = string.Empty;
        public string Message     { get; set; } = string.Empty;
        public string Type        { get; set; } = string.Empty;
        public string Priority    { get; set; } = string.Empty;
        public string? ActionUrl  { get; set; }
        public string? Icon       { get; set; }
        public string? IconColor  { get; set; }
        public bool   IsRead      { get; set; }
        public string TimeAgo     { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public interface INotificationService
    {
        /// <summary>جلب إشعارات المستخدم حسب أدواره</summary>
        Task<List<NotificationDto>> GetForUserAsync(string userId, IList<string> userRoles, int take = 15);

        /// <summary>عدد الغير مقروءة</summary>
        Task<int> GetUnreadCountAsync(string userId, IList<string> userRoles);

        /// <summary>تعيين مقروء</summary>
        Task MarkReadAsync(Guid notificationId, string userId);

        /// <summary>تعيين الكل مقروء</summary>
        Task MarkAllReadAsync(string userId, IList<string> userRoles);

        /// <summary>إنشاء إشعار جديد</summary>
        Task<Notification> CreateAsync(
            string title,
            string message,
            NotificationType type,
            string[] targetRoles,
            NotificationPriority priority = NotificationPriority.Normal,
            string? actionUrl  = null,
            string? icon       = null,
            string? iconColor  = null,
            string? createdBy  = null);
    }
}
