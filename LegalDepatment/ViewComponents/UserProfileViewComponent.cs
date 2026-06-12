using LegalDepatment.Models.Entities;
using LegalDepatment.ViewModels.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LegalDepatment.ViewComponents
{
    [ViewComponent(Name = "UserRoles")]
    public class UserProfileViewComponent : ViewComponent
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHttpContextAccessor _httpContext;

        public UserProfileViewComponent(RoleManager<IdentityRole> roleManager,
                               UserManager<ApplicationUser> userManager,
                               IHttpContextAccessor httpContext)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _httpContext = httpContext;
        }

        public async Task<IViewComponentResult> InvokeAsync(string? userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return View("NotFound");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                ViewBag.ErrorMessage = $"User with ID '{userId}' was not found.";
                return View("NotFound");
            }

            var currentUser = await _userManager.GetUserAsync(_httpContext.HttpContext.User);
            if (currentUser == null)
                return View("NotFound");

            var roles = await _roleManager.Roles
                                          .OrderBy(r => r.Name)
                                          .ToListAsync();

            var userRolesListVM = new List<UserRolesVM>();

            foreach (var role in roles)
            {
                if (role.Name == "Prog" && !await _userManager.IsInRoleAsync(currentUser, "Prog"))
                    continue;

                userRolesListVM.Add(new UserRolesVM
                {
                    RoleId = role.Id,
                    RoleName = role.Name,
                    IsSelected = await _userManager.IsInRoleAsync(user, role.Name!)
                });
            }

            ViewBag.UserId = userId;
            return View(userRolesListVM);
        }
    }
}
