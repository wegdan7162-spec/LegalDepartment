using Microsoft.AspNetCore.Identity;

public class UserDto
{
    public string Id          { get; set; } = "";
    public string FullName    { get; set; } = "";
    public string Email       { get; set; } = "";
    public string UserName    { get; set; } = "";
    public string PhoneNumber { get; set; } = "";
    public string Role        { get; set; } = "";
    public bool   IsActive    { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

public class UserManagementService
{
    private readonly UserManager<IdentityUser>  _userManager;
    private readonly RoleManager<IdentityRole>  _roleManager;

    public UserManagementService(
        UserManager<IdentityUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    // ─── جلب كل المستخدمين ──────────────────────────────────────────────────
    public async Task<List<UserDto>> GetAllUsersAsync()
    {
        var result = new List<UserDto>();
        foreach (var user in _userManager.Users.ToList())
        {
            var roles = await _userManager.GetRolesAsync(user);
            result.Add(new UserDto
            {
                Id          = user.Id,
                FullName    = user.UserName ?? "",
                Email       = user.Email    ?? "",
                UserName    = user.UserName ?? "",
                PhoneNumber = user.PhoneNumber ?? "",
                Role        = roles.FirstOrDefault() ?? "",
                IsActive    = !await _userManager.IsLockedOutAsync(user)
            });
        }
        return result;
    }

    // ─── إضافة مستخدم ───────────────────────────────────────────────────────
    public async Task<(bool Success, string Message)> CreateUserAsync(
        UserDto dto, string password)
    {
        var user = new IdentityUser
        {
            UserName    = dto.UserName,
            Email       = dto.Email,
            PhoneNumber = dto.PhoneNumber
        };

        var result = await _userManager.CreateAsync(user, password);
        if (!result.Succeeded)
            return (false, string.Join(" | ", result.Errors.Select(e => e.Description)));

        if (!string.IsNullOrEmpty(dto.Role))
            await _userManager.AddToRoleAsync(user, dto.Role);

        return (true, "تم إنشاء المستخدم بنجاح");
    }

    // ─── تعديل مستخدم ───────────────────────────────────────────────────────
    public async Task<(bool Success, string Message)> UpdateUserAsync(UserDto dto)
    {
        var user = await _userManager.FindByIdAsync(dto.Id);
        if (user == null) return (false, "المستخدم غير موجود");

        user.Email       = dto.Email;
        user.PhoneNumber = dto.PhoneNumber;
        user.UserName    = dto.UserName;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
            return (false, string.Join(" | ", result.Errors.Select(e => e.Description)));

        // تحديث الدور
        var currentRoles = await _userManager.GetRolesAsync(user);
        await _userManager.RemoveFromRolesAsync(user, currentRoles);
        if (!string.IsNullOrEmpty(dto.Role))
            await _userManager.AddToRoleAsync(user, dto.Role);

        return (true, "تم تحديث المستخدم بنجاح");
    }

    // ─── حذف مستخدم ─────────────────────────────────────────────────────────
    public async Task<(bool Success, string Message)> DeleteUserAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return (false, "المستخدم غير موجود");

        var result = await _userManager.DeleteAsync(user);
        return result.Succeeded
            ? (true,  "تم حذف المستخدم")
            : (false, string.Join(" | ", result.Errors.Select(e => e.Description)));
    }

    // ─── تفعيل / تعطيل ──────────────────────────────────────────────────────
    public async Task<bool> ToggleUserStatusAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return false;

        if (await _userManager.IsLockedOutAsync(user))
            await _userManager.SetLockoutEndDateAsync(user, null);
        else
            await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);

        return true;
    }

    // ─── إحصائيات ───────────────────────────────────────────────────────────
    public async Task<Dictionary<string, int>> GetRoleStatsAsync()
    {
        var stats = new Dictionary<string, int>();
        foreach (var role in AppRoles.All)
        {
            var users = await _userManager.GetUsersInRoleAsync(role);
            stats[role] = users.Count;
        }
        return stats;
    }
}
