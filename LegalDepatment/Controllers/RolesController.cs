using LegalDepatment.Classes;
using LegalDepatment.Models.Entities;
using LegalDepatment.Models.Interfaces;
using LegalDepatment.ViewModels.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LegalDepatment.Controllers
{
    //  [Authorize(Roles = "Prog,Admin")]
    [ViewLayout("_LayoutDashboard")]
    public class RolesController : BaseController
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IUnitOfWork<UserProfile> _userProfile;
        private readonly IEmailSender _emailSender;

        public RolesController(RoleManager<IdentityRole> roleManager,
                               UserManager<ApplicationUser> userManager,
                               SignInManager<ApplicationUser> signInManager,
                               IUnitOfWork<UserProfile> userProfile,
                               IEmailSender emailSender,
                               IWebHostEnvironment host) : base(host)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _signInManager = signInManager;
            _userProfile = userProfile;
            _emailSender = emailSender;
        }

        public async Task<IActionResult> Index(string roleInUse)
        {
            ViewBag.RoleInUse = roleInUse;

            var user = await _userManager.GetUserAsync(User);

            var roles = await _roleManager.Roles
                                          .OrderBy(r => r.Name)
                                          .ToListAsync();

            bool isProg = user != null && await _userManager.IsInRoleAsync(user, "Prog");
            if (!isProg)
                roles = roles.Where(r => r.Name != "Prog").ToList();

            var rolesVM = new List<RoleVM>();

            foreach (var role in roles)
            {
                rolesVM.Add(new RoleVM
                {
                    Id = role.Id,
                    Name = role.Name,
                    UsersCount = (await _userManager.GetUsersInRoleAsync(role.Name)).Count
                });
            }

            return View(rolesVM);
        }

        [Authorize(Roles = "Prog,Admin")]
        public IActionResult CreateRole()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateRole(CreateRoleVM model, List<string> permissions)
        {
            if (!ModelState.IsValid)
                return View(model);

            var newRole = new IdentityRole
            {
                Name = model.Name,
                ConcurrencyStamp = Guid.NewGuid().ToString()
            };

            var result = await _roleManager.CreateAsync(newRole);

            if (result.Succeeded)
            {
                // حفظ الصلاحيات المختارة مباشرة
                foreach (var p in permissions ?? new List<string>())
                    await _roleManager.AddClaimAsync(newRole,
                        new System.Security.Claims.Claim("Permission", p));

                TempData["SuccessMessage"] = $"تم إنشاء الدور '{model.Name}' وحفظ صلاحياته بنجاح";
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            TempData["ErrorMessage"] = "Failed to create the role";
            return View(model);
        }

        [Authorize(Roles = "Prog,Admin")]
        public async Task<IActionResult> EditRole(string id)
        {
            if (string.IsNullOrEmpty(id))
                return View("NotFound");

            var role = await _roleManager.FindByIdAsync(id);
            if (role == null)
            {
                ViewBag.Message = $"Cannot find role with Id={id}";
                return View("NotFound");
            }

            var model = new EditRoleVM
            {
                Id = role.Id,
                RoleName = role.Name
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditRole(EditRoleVM model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var role = await _roleManager.FindByIdAsync(model.Id);
            if (role == null)
            {
                ViewBag.Message = $"Cannot find role with Id={model.Id}";
                return View("NotFound");
            }

            role.Name = model.RoleName;
            var result = await _roleManager.UpdateAsync(role);

            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = $"Role '{role.Name}' updated successfully";
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            TempData["ErrorMessage"] = $"Failed to update role '{role.Name}'";
            return View(model);
        }

        // ============================================================
        // Permissions Management
        // ============================================================

        public async Task<IActionResult> Permissions(string roleId)
        {
            if (string.IsNullOrEmpty(roleId))
                return RedirectToAction(nameof(Index));

            var role = await _roleManager.FindByIdAsync(roleId);
            if (role == null) return View("NotFound");

            var roleClaims = await _roleManager.GetClaimsAsync(role);
            var grantedValues = roleClaims
                .Where(c => c.Type == "Permission")
                .Select(c => c.Value)
                .ToHashSet();

            ViewBag.RoleId   = roleId;
            ViewBag.RoleName = role.Name;
            ViewBag.Granted  = grantedValues;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SavePermissions(string roleId, List<string> permissions)
        {
            var role = await _roleManager.FindByIdAsync(roleId);
            if (role == null) return View("NotFound");

            // احذف كل claims الصلاحيات الحالية
            var existing = await _roleManager.GetClaimsAsync(role);
            foreach (var c in existing.Where(c => c.Type == "Permission"))
                await _roleManager.RemoveClaimAsync(role, c);

            // أضف الصلاحيات الجديدة
            permissions ??= new List<string>();
            foreach (var p in permissions)
                await _roleManager.AddClaimAsync(role, new System.Security.Claims.Claim("Permission", p));

            TempData["SuccessMessage"] = $"تم حفظ صلاحيات الدور '{role.Name}' بنجاح.";
            return RedirectToAction(nameof(Permissions), new { roleId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Prog,Admin")]
        public async Task<IActionResult> DeleteRole(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                TempData["ErrorMessage"] = "Invalid role id.";
                return RedirectToAction(nameof(Index));
            }

            var role = await _roleManager.FindByIdAsync(id);
            if (role == null)
            {
                TempData["ErrorMessage"] = $"Role with Id='{id}' not found.";
                return RedirectToAction(nameof(Index));
            }

            var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name);
            if (usersInRole.Any())
            {
                TempData["ErrorMessage"] = $"Cannot delete role '{role.Name}' because it is in use.";
                return RedirectToAction("Index", new { roleInUse = role.Name });
            }

            var result = await _roleManager.DeleteAsync(role);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = $"Role '{role.Name}' deleted successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = $"Failed to delete role '{role.Name}'.";
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
            }

            return RedirectToAction("Index");
        }
    }
}
