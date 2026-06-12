using LegalDepatment.Classes;
using LegalDepatment.Classes.Middlewares;
using LegalDepatment.Models;
using LegalDepatment.Models.Entities;
using LegalDepatment.Models.Interfaces;
using LegalDepatment.Models.Repositories;
using LegalDepatment.Models.UnitOfWork;
using LegalDepatment.Services;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ==============================
// 1) MVC — كل الصفحات تتطلب تسجيل دخول افتراضياً
// (الاستثناءات معلّمة بـ [AllowAnonymous] مثل صفحة Login)
// ==============================
builder.Services.AddControllersWithViews(options =>
{
    var policy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
    options.Filters.Add(new Microsoft.AspNetCore.Mvc.Authorization.AuthorizeFilter(policy));
});

// ==============================
// 2) Database
// ==============================
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
    .ConfigureWarnings(w =>
        w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning))
);

// ==============================
// 3) Identity
// ==============================
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireDigit = false;

    options.SignIn.RequireConfirmedEmail = true;

    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// ==============================
// 4) Data Protection — تثبيت الـ Keys حتى لا تنتهي صلاحية الـ Cookie عند كل Restart
// ==============================
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(
        new System.IO.DirectoryInfo(
            Path.Combine(builder.Environment.ContentRootPath, "DataProtection-Keys")))
    .SetApplicationName("LegalDepatment");

// ==============================
// 5) Cookie configuration
// ==============================
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath        = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan   = TimeSpan.FromDays(30);   // يبقى مسجل 30 يوم
    options.SlidingExpiration = true;                   // يتجدد عند كل طلب
    options.Cookie.HttpOnly  = true;
    options.Cookie.Name      = "LegalDepatment.Auth";
});

// ==============================
// 5) Unit of Work (Generic Repository)
// ==============================
builder.Services.AddScoped(typeof(IUnitOfWork<>), typeof(UnitOfWork<>));

// ==============================
// 6) Email Sender
// ==============================
var mailSettings = builder.Configuration.GetSection("MailSettings").Get<MailSettings>();
if (mailSettings != null)
    builder.Services.AddSingleton(mailSettings);

builder.Services.AddTransient<IEmailSender, EmailSender>();

// ==============================
// 7) AutoMapper
// ==============================
builder.Services.AddAutoMapper(typeof(MappingProfile));

// ==============================
// 8) Memory Cache
// ==============================
builder.Services.AddMemoryCache();

// ==============================
// 9) HttpContextAccessor
// ==============================
builder.Services.AddHttpContextAccessor();

// ==============================
// 10) Notification Service
// ==============================
builder.Services.AddScoped<INotificationService, NotificationService>();

// ==============================
// 11) Permission Service
// ==============================
builder.Services.AddScoped<IPermissionService, PermissionService>();

// ==============================
// Build
// ==============================
var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// SiteState middleware - يجب أن يكون قبل Authentication
app.UseMiddleware<SiteStateMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Admin}/{action=Index}/{id?}");

// ==============================
// Seed: جميع الأدوار + SuperAdmin
// ==============================
using (var scope = app.Services.CreateScope())
{
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    // ── Seed الأدوار الثمانية الجديدة ─────────────────────────────────────
    foreach (var role in AppRoles.All)
    {
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));
    }

    const string roleName  = "Prog";
    const string userEmail = "admin@legal.ly";
    const string userPass  = "Admin@123456";

    // 1. إنشاء دور Prog إن لم يكن موجوداً
    if (!await roleManager.RoleExistsAsync(roleName))
    {
        var progRole = new IdentityRole(roleName) { ConcurrencyStamp = Guid.NewGuid().ToString() };
        await roleManager.CreateAsync(progRole);

        // 2. إضافة كامل الصلاحيات (14 وحدة × 4 عمليات = 56 صلاحية) للدور
        var modules = new[]
        {
            "Dashboard","Users","Roles","LegalMembers","SessionAttendance",
            "Lawsuits","Courts","Branches","Plaintiffs","Consultations",
            "PrivateLawyers","DocumentRecords","MailRecords","Reports"
        };
        var actions = new[] { "View", "Add", "Edit", "Delete" };

        foreach (var module in modules)
            foreach (var action in actions)
                await roleManager.AddClaimAsync(progRole,
                    new System.Security.Claims.Claim("Permission", $"{module}.{action}"));
    }

    // 3. إنشاء أول مستخدم SuperAdmin إن لم يكن موجوداً
    if (await userManager.FindByEmailAsync(userEmail) == null)
    {
        var admin = new ApplicationUser
        {
            UserName       = userEmail,
            Email          = userEmail,
            FullName       = "مدير النظام",
            JobTitle       = LegalDepatment.Models.Entities.JobTitle.مدير_عام,
            EmailConfirmed = true,           // مهم: RequireConfirmedEmail = true
            CreatedDate    = DateTime.UtcNow
        };

        var result = await userManager.CreateAsync(admin, userPass);
        if (result.Succeeded)
            await userManager.AddToRoleAsync(admin, roleName);
    }

    // ──────────────────────────────────────────────────────────
    // 4. حسابات تجريبية: عضو قانوني + رئيس قسم + مدير إدارة
    // ──────────────────────────────────────────────────────────
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    async Task<ApplicationUser?> SeedUser(string email, string pass, string fullName,
        LegalDepatment.Models.Entities.JobTitle job, string role)
    {
        var existing = await userManager.FindByEmailAsync(email);
        if (existing != null) return existing;

        var u = new ApplicationUser
        {
            UserName       = email,
            Email          = email,
            FullName       = fullName,
            JobTitle       = job,
            EmailConfirmed = true,
            CreatedDate    = DateTime.UtcNow
        };
        var r = await userManager.CreateAsync(u, pass);
        if (!r.Succeeded) return null;
        await userManager.AddToRoleAsync(u, role);
        return u;
    }

    var memberUser = await SeedUser("member@legal.ly",  "Member@123456",  "عضو قانوني تجريبي",
        LegalDepatment.Models.Entities.JobTitle.عضو_قانوني, AppRoles.Employee);
    await SeedUser("head@legal.ly",    "Head@123456",    "رئيس قسم تجريبي",
        LegalDepatment.Models.Entities.JobTitle.رئيس_قسم, AppRoles.DepartmentHead);
    await SeedUser("manager@legal.ly", "Manager@123456", "مدير إدارة تجريبي",
        LegalDepatment.Models.Entities.JobTitle.مدير, AppRoles.AdministrationManager);

    // ربط حساب العضو بسجل عضو قانوني (مطلوب للوحة تحكم العضو)
    if (memberUser != null &&
        !db.LegalMembers.Any(m => m.UserId == memberUser.Id))
    {
        db.LegalMembers.Add(new LegalDepatment.Models.Entities.LegalMember
        {
            Id         = Guid.NewGuid(),
            MemberName = "عضو قانوني تجريبي",
            UserId     = memberUser.Id,
            Created    = DateTime.UtcNow
        });
        await db.SaveChangesAsync();
    }

    // ──────────────────────────────────────────────────────────
    // 5. منح دور SuperAdmin كل الصلاحيات (تُزامَن عند كل تشغيل،
    //    فأي وحدة جديدة تنضاف لـ AppModules تصله صلاحيتها تلقائياً)
    // ──────────────────────────────────────────────────────────
    var saRole = await roleManager.FindByNameAsync(AppRoles.SuperAdmin);
    if (saRole != null)
    {
        var saClaims = await roleManager.GetClaimsAsync(saRole);
        foreach (var module in AppModules.AllModules.Keys)
            foreach (var action in AppActions.All.Keys)
            {
                var val = AppActions.ClaimValue(module, action);
                if (!saClaims.Any(c => c.Type == "Permission" && c.Value == val))
                    await roleManager.AddClaimAsync(saRole,
                        new System.Security.Claims.Claim("Permission", val));
            }
    }

    // 6. مستخدم سوبر أدمن جاهز للاستخدام
    await SeedUser("superadmin@legal.ly", "Super@123456", "السوبر أدمن",
        LegalDepatment.Models.Entities.JobTitle.مدير_عام, AppRoles.SuperAdmin);
}

app.Run();
