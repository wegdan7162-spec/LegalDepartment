using LegalDepatment.Models;
using LegalDepatment.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace LegalDepatment.Services
{
    public class NotificationService : INotificationService
    {
        private readonly ApplicationDbContext _db;

        public NotificationService(ApplicationDbContext db)
        {
            _db = db;
        }

        // ─── helpers ───────────────────────────────────────────────
        private static bool CanSee(Notification n, IList<string> roles)
        {
            if (string.IsNullOrEmpty(n.TargetRoles)) return true;
            var targets = n.TargetRoles.Split(',', StringSplitOptions.RemoveEmptyEntries);
            return roles.Any(r => targets.Contains(r, StringComparer.OrdinalIgnoreCase));
        }

        private static string TimeAgo(DateTime utc)
        {
            var diff = DateTime.UtcNow - utc;
            if (diff.TotalMinutes < 1)  return "الآن";
            if (diff.TotalMinutes < 60) return $"منذ {(int)diff.TotalMinutes} دقيقة";
            if (diff.TotalHours   < 24) return $"منذ {(int)diff.TotalHours} ساعة";
            if (diff.TotalDays    < 7)  return $"منذ {(int)diff.TotalDays} يوم";
            return utc.ToLocalTime().ToString("dd/MM/yyyy");
        }

        private static string DefaultIcon(NotificationType t) => t switch
        {
            NotificationType.NewCase          => "bi-journal-plus",
            NotificationType.UpcomingSession  => "bi-calendar-event",
            NotificationType.JudgmentIssued   => "bi-check2-circle",
            NotificationType.NewAppeal        => "bi-arrow-repeat",
            NotificationType.NewConsultation  => "bi-chat-square-text",
            NotificationType.ApprovalNeeded   => "bi-hand-thumbs-up",
            NotificationType.MonthlyReport    => "bi-file-earmark-bar-graph",
            NotificationType.TreasuryCheck    => "bi-safe",
            NotificationType.UserActivity     => "bi-activity",
            NotificationType.SystemAlert      => "bi-exclamation-triangle",
            _                                 => "bi-bell"
        };

        private static string DefaultColor(NotificationType t) => t switch
        {
            NotificationType.NewCase          => "#5450d4",
            NotificationType.UpcomingSession  => "#2980b9",
            NotificationType.JudgmentIssued   => "#27ae60",
            NotificationType.NewAppeal        => "#e8962a",
            NotificationType.NewConsultation  => "#9b59b6",
            NotificationType.ApprovalNeeded   => "#e05252",
            NotificationType.MonthlyReport    => "#1abc9c",
            NotificationType.TreasuryCheck    => "#c8a227",
            NotificationType.UserActivity     => "#8885b8",
            NotificationType.SystemAlert      => "#e05252",
            _                                 => "#5450d4"
        };

        private NotificationDto ToDto(Notification n, bool isRead) => new()
        {
            Id        = n.Id,
            Title     = n.Title,
            Message   = n.Message,
            Type      = n.Type.ToString(),
            Priority  = n.Priority.ToString(),
            ActionUrl = n.ActionUrl,
            Icon      = n.Icon ?? DefaultIcon(n.Type),
            IconColor = n.IconColor ?? DefaultColor(n.Type),
            IsRead    = isRead,
            TimeAgo   = TimeAgo(n.Created),
            CreatedAt = n.Created,
        };

        // ─── interface impl ────────────────────────────────────────

        public async Task<List<NotificationDto>> GetForUserAsync(
            string userId, IList<string> userRoles, int take = 15)
        {
            var all = await _db.Notifications
                .AsNoTracking()
                .Where(n => n.IsActive)
                .OrderByDescending(n => n.Created)
                .Take(100)
                .Include(n => n.NotificationUsers.Where(nu => nu.UserId == userId))
                .ToListAsync();

            var readIds = await _db.NotificationUsers
                .AsNoTracking()
                .Where(nu => nu.UserId == userId && nu.IsRead)
                .Select(nu => nu.NotificationId)
                .ToHashSetAsync();

            return all
                .Where(n => CanSee(n, userRoles))
                .Take(take)
                .Select(n => ToDto(n, readIds.Contains(n.Id)))
                .ToList();
        }

        public async Task<int> GetUnreadCountAsync(string userId, IList<string> userRoles)
        {
            var all = await _db.Notifications
                .AsNoTracking()
                .Where(n => n.IsActive)
                .ToListAsync();

            var readIds = await _db.NotificationUsers
                .AsNoTracking()
                .Where(nu => nu.UserId == userId && nu.IsRead)
                .Select(nu => nu.NotificationId)
                .ToHashSetAsync();

            return all
                .Where(n => CanSee(n, userRoles) && !readIds.Contains(n.Id))
                .Count();
        }

        public async Task MarkReadAsync(Guid notificationId, string userId)
        {
            var nu = await _db.NotificationUsers
                .FirstOrDefaultAsync(x => x.NotificationId == notificationId && x.UserId == userId);

            if (nu is null)
            {
                _db.NotificationUsers.Add(new NotificationUser
                {
                    NotificationId = notificationId,
                    UserId  = userId,
                    IsRead  = true,
                    ReadAt  = DateTime.UtcNow,
                });
            }
            else
            {
                nu.IsRead = true;
                nu.ReadAt = DateTime.UtcNow;
            }

            await _db.SaveChangesAsync();
        }

        public async Task MarkAllReadAsync(string userId, IList<string> userRoles)
        {
            var all = await _db.Notifications
                .AsNoTracking()
                .Where(n => n.IsActive)
                .ToListAsync();

            var visible = all.Where(n => CanSee(n, userRoles)).Select(n => n.Id).ToList();

            var existing = await _db.NotificationUsers
                .Where(nu => nu.UserId == userId && visible.Contains(nu.NotificationId))
                .ToListAsync();

            var existingIds = existing.Select(e => e.NotificationId).ToHashSet();

            // update existing
            foreach (var nu in existing)
            { nu.IsRead = true; nu.ReadAt = DateTime.UtcNow; }

            // add missing
            var missing = visible.Where(id => !existingIds.Contains(id))
                .Select(id => new NotificationUser
                {
                    NotificationId = id,
                    UserId  = userId,
                    IsRead  = true,
                    ReadAt  = DateTime.UtcNow,
                });

            _db.NotificationUsers.AddRange(missing);
            await _db.SaveChangesAsync();
        }

        public async Task<Notification> CreateAsync(
            string title, string message,
            NotificationType type, string[] targetRoles,
            NotificationPriority priority = NotificationPriority.Normal,
            string? actionUrl = null, string? icon = null,
            string? iconColor = null, string? createdBy = null)
        {
            var n = new Notification
            {
                Title       = title,
                Message     = message,
                Type        = type,
                Priority    = priority,
                TargetRoles = string.Join(",", targetRoles),
                ActionUrl   = actionUrl,
                Icon        = icon,
                IconColor   = iconColor,
                CreatedByUserId = createdBy,
                IsActive    = true,
            };

            _db.Notifications.Add(n);
            await _db.SaveChangesAsync();
            return n;
        }
    }
}
