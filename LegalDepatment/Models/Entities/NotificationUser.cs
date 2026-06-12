namespace LegalDepatment.Models.Entities
{
    /// <summary>
    /// يتتبع حالة قراءة كل إشعار لكل مستخدم
    /// </summary>
    public class NotificationUser
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid NotificationId { get; set; }
        public Notification Notification { get; set; } = null!;

        public string UserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = null!;

        public bool IsRead { get; set; } = false;
        public DateTime? ReadAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
