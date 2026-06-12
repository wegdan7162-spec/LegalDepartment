using LegalDepatment.Classes;
using LegalDepatment.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LegalDepatment.Controllers
{
    [ViewLayout("_LayoutDashboard")]
    public class UserActivityController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        public UserActivityController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(string? search)
        {
            var query = _userManager.Users
                .Include(u => u.UserProfile)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(u => (u.FullName != null && u.FullName.Contains(search)) ||
                                         (u.Email != null && u.Email.Contains(search)));

            var users = await query.OrderByDescending(u => u.LastAccessTime ?? u.CreatedDate).ToListAsync();

            // إضافة الأدوار لكل مستخدم
            var result = new List<(ApplicationUser User, IList<string> Roles)>();
            foreach (var u in users)
                result.Add((u, await _userManager.GetRolesAsync(u)));

            ViewBag.Search = search;
            ViewBag.Total = users.Count;
            ViewBag.Active = users.Count(u => u.LastAccessTime.HasValue &&
                             u.LastAccessTime.Value > DateTime.UtcNow.AddDays(-30));
            return View(result);
        }
    }
}
