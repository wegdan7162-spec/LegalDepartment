using LegalDepatment.Models.Entities;
using Microsoft.AspNetCore.Identity;

namespace LegalDepatment.Classes
{
    public interface IPermissionService
    {
        Task<bool> HasPermissionAsync(string userId, string module, string action);
        Task<Dictionary<string, bool[]>> GetUserPermissionsAsync(string userId);
    }

    public class PermissionService : IPermissionService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole>    _roleManager;

        public PermissionService(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole>    roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<bool> HasPermissionAsync(string userId, string module, string action)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;

            // Admin أو Prog لهم كل الصلاحيات
            if (await _userManager.IsInRoleAsync(user, "Admin") ||
                await _userManager.IsInRoleAsync(user, "Prog"))
                return true;

            var claimValue = AppActions.ClaimValue(module, action);
            var roleNames  = await _userManager.GetRolesAsync(user);

            foreach (var roleName in roleNames)
            {
                var role = await _roleManager.FindByNameAsync(roleName);
                if (role == null) continue;

                var claims = await _roleManager.GetClaimsAsync(role);
                if (claims.Any(c => c.Type == "Permission" && c.Value == claimValue))
                    return true;
            }
            return false;
        }

        /// <summary>
        /// يرجع dictionary: module => bool[4] { View, Add, Edit, Delete }
        /// </summary>
        public async Task<Dictionary<string, bool[]>> GetUserPermissionsAsync(string userId)
        {
            var result = new Dictionary<string, bool[]>();

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return result;

            bool isSuperUser = await _userManager.IsInRoleAsync(user, "Admin") ||
                               await _userManager.IsInRoleAsync(user, "Prog");

            var roleNames = await _userManager.GetRolesAsync(user);
            var allClaims = new HashSet<string>();

            foreach (var roleName in roleNames)
            {
                var role = await _roleManager.FindByNameAsync(roleName);
                if (role == null) continue;
                var claims = await _roleManager.GetClaimsAsync(role);
                foreach (var c in claims.Where(c => c.Type == "Permission"))
                    allClaims.Add(c.Value);
            }

            foreach (var module in AppModules.AllModules.Keys)
            {
                result[module] = new bool[]
                {
                    isSuperUser || allClaims.Contains(AppActions.ClaimValue(module, AppActions.View)),
                    isSuperUser || allClaims.Contains(AppActions.ClaimValue(module, AppActions.Add)),
                    isSuperUser || allClaims.Contains(AppActions.ClaimValue(module, AppActions.Edit)),
                    isSuperUser || allClaims.Contains(AppActions.ClaimValue(module, AppActions.Delete)),
                };
            }
            return result;
        }
    }
}
