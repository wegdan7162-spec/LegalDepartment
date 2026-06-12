using LegalDepatment.Models.Entities;
using LegalDepatment.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LegalDepatment.Controllers
{
    [Authorize]
    public class NotificationsController : Controller
    {
        private readonly INotificationService _svc;
        private readonly UserManager<ApplicationUser> _users;

        public NotificationsController(INotificationService svc, UserManager<ApplicationUser> users)
        {
            _svc   = svc;
            _users = users;
        }

        // ── helper ──────────────────────────────────────────────────
        private async Task<(string userId, IList<string> roles)> GetContext()
        {
            var user  = await _users.GetUserAsync(User);
            var roles = user is null ? new List<string>() : await _users.GetRolesAsync(user);
            return (user?.Id ?? string.Empty, roles);
        }

        // ── AJAX: dropdown data ──────────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> GetDropdown()
        {
            var (uid, roles) = await GetContext();
            if (string.IsNullOrEmpty(uid))
                return Json(new { count = 0, items = new object[0] });

            var items  = await _svc.GetForUserAsync(uid, roles, 10);
            var count  = await _svc.GetUnreadCountAsync(uid, roles);

            return Json(new { count, items });
        }

        // ── AJAX: unread count only ──────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> GetCount()
        {
            var (uid, roles) = await GetContext();
            var count = string.IsNullOrEmpty(uid) ? 0 : await _svc.GetUnreadCountAsync(uid, roles);
            return Json(new { count });
        }

        // ── AJAX: mark one read ──────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkRead(Guid id)
        {
            var (uid, _) = await GetContext();
            if (!string.IsNullOrEmpty(uid))
                await _svc.MarkReadAsync(id, uid);
            return Json(new { ok = true });
        }

        // ── AJAX: mark all read ──────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAllRead()
        {
            var (uid, roles) = await GetContext();
            if (!string.IsNullOrEmpty(uid))
                await _svc.MarkAllReadAsync(uid, roles);
            return Json(new { ok = true });
        }

        // ── Full page ────────────────────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var (uid, roles) = await GetContext();
            var items = string.IsNullOrEmpty(uid)
                ? new List<NotificationDto>()
                : await _svc.GetForUserAsync(uid, roles, 50);

            ViewData["Title"] = "الإشعارات";
            return View(items);
        }

        // ── ADMIN: create notification (Prog only) ───────────────────
        [HttpGet, Authorize(Roles = "Prog,Admin")]
        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Prog,Admin")]
        public async Task<IActionResult> Create(
            string title, string message,
            NotificationType type, NotificationPriority priority,
            string targetRoles, string? actionUrl)
        {
            var roles = (targetRoles ?? string.Empty)
                .Split(',', StringSplitOptions.RemoveEmptyEntries);

            var uid = _users.GetUserId(User);
            await _svc.CreateAsync(title, message, type, roles, priority, actionUrl, createdBy: uid);

            TempData["Success"] = "تم إرسال الإشعار بنجاح";
            return RedirectToAction(nameof(Index));
        }
    }
}
