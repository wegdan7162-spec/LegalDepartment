using LegalDepatment.Classes;
using LegalDepatment.Models;
using LegalDepatment.Models.Entities;
using LegalDepatment.Models.Interfaces;
using LegalDepatment.ViewModels.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PasswordGenerator;

namespace LegalDepatment.Controllers
{
   // [Authorize(Roles = "Prog,Admin")]
    //[Authorize(Policy = "AdminOrProgPolicy")]

    [ViewLayout("_LayoutDashboard")]
    public class UsersController : BaseController
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IUnitOfWork<UserProfile> _userProfile;
        private readonly IUnitOfWork<Employee> _employee;
        private readonly IEmailSender _emailSender;
        private readonly IServiceProvider _serviceProvider;
        private readonly IWebHostEnvironment _host;
        private readonly ApplicationDbContext _db;

        public UsersController(RoleManager<IdentityRole> roleManager,
                               UserManager<ApplicationUser> userManager,
                               SignInManager<ApplicationUser> signInManager,
                               IUnitOfWork<UserProfile> userProfile,
                               IUnitOfWork<Employee> employee,
                               IEmailSender emailSender,
                               IServiceProvider serviceProvider,
                               IWebHostEnvironment host,
                               ApplicationDbContext db) : base(host)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _signInManager = signInManager;
            _userProfile = userProfile;
            _employee = employee;
            _emailSender = emailSender;
            _serviceProvider = serviceProvider;
            _host = host;
            _db = db;
        }




        public async Task<IActionResult> Index(string userList)
        {
            var currentUser = await _userManager.GetUserAsync(User);

            var query = _userManager.Users
                                    .Include(u => u.UserProfile)
                                    .AsNoTracking();

            bool currentIsProg = currentUser != null && await _userManager.IsInRoleAsync(currentUser, "Prog");
            if (!currentIsProg)
            {
                var progUsers = await _userManager.GetUsersInRoleAsync("Prog");
                var progIds = progUsers.Select(u => u.Id).ToHashSet();

                query = query.Where(u => !progIds.Contains(u.Id));
            }

            query = query.OrderByDescending(u => u.CreatedDate);

            var users = await query.ToListAsync();



            ViewBag.AllUsers = users.Count();
            ViewBag.Confirmed = users.Where(u => u.EmailConfirmed == true).Count();
            ViewBag.Unconfirmed = users.Where(u => u.EmailConfirmed == false).Count();
            ViewBag.Locked = users.Where(u => u.LockoutEnd > DateTime.UtcNow).Count();
            ViewBag.UserList = userList;


            return userList switch
            {
                "Confirmed" => View(users.Where(u => u.EmailConfirmed)),
                "Unconfirmed" => View(users.Where(u => !u.EmailConfirmed)),
                "Locked" => View(users.Where(u => u.LockoutEnd > DateTime.UtcNow)),
                _ => View(users)
            };

        }

                //if (userList == "Confirmed")
                //{
                //    return View(users.Where(u => u.EmailConfirmed == true));
                //}
                //else if (userList == "Unconfirmed")
                //{
                //    return View(users.Where(u => u.EmailConfirmed == false));
                //}
                //else if (userList == "Locked")
                //{
                //    return View(users.Where(u => u.LockoutEnd > DateTime.UtcNow));
                //}
                //else
                //{
                //    return View(users);
                //}
            

        public async Task<IActionResult> EditUser(string id)
        {

            if (string.IsNullOrWhiteSpace(id))
            {
                ViewBag.ErrorMessage = "Invalid user id";
                return View("NotFound");
            }


            {
                //var user1 = await _userManager.FindByIdAsync(id);
                //if (user1 == null)
                //{
                //    ViewBag.ErrorMessage = $"Cannot be found User with Id={id}";
                //    return View("NotFound");
                //}

                //string? displayName1 = await _userProfile.Repository.GetWhere(p => p.UserId == user1.Id).Select(n => n.DisplayName).FirstOrDefaultAsync();

                //----------------------------------------------------------------------

                //var user2 = await _userManager.Users
                //                             .Include(p => p.UserProfile)
                //                             .Where(u => u.Id == id)
                //                             .FirstOrDefaultAsync();
            }



            var user = await _userManager.Users
                                         .Include(p => p.UserProfile)
                                         .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
            {
                ViewBag.ErrorMessage = $"User with Id={id} was not found.";
                return View("NotFound");
            }

            string? displayName = user.UserProfile?.DisplayName;


            ViewBag.userId = user.Id; //ViewComponent لاستعمالها في

            var userRoles = await _userManager.GetRolesAsync(user);
            var userClaims = await _userManager.GetClaimsAsync(user);



            var editUserVM = new EditUserVM
            {
                Id            = user.Id,
                FullName      = user.FullName ?? string.Empty,
                Email         = user.Email ?? string.Empty,
                PhoneNumber   = user.PhoneNumber,
                JobTitle      = user.JobTitle,
                EmailConfirmed = user.EmailConfirmed,
                LastAccessTime = user.LastAccessTime,
                Age           = user.Age,
                LockoutEnd    = user.LockoutEnd,
                CreatedDate   = user.CreatedDate,
                ModifiedDate  = user.ModifiedDate,
                Claims        = userClaims.Select(c => c.Value)?.ToList() ?? new List<string>(),
                Roles         = userRoles?.ToList() ?? new List<string>(),
                DisplayName   = displayName,
            };

            return View(editUserVM);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(EditUserVM editUserVM)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please fill all required fields correctly.";
                return RedirectToAction("EditUser", new { id = editUserVM.Id });
            }

            var user = await _userManager.FindByIdAsync(editUserVM.Id);

            if (user == null)
            {
                TempData["ErrorMessage"] = $"User with Id {editUserVM.Id} was not found.";
                return RedirectToAction("Users");
            }

            try
            {
                user.FullName    = editUserVM.FullName;
                user.Email       = editUserVM.Email;
                user.UserName    = editUserVM.Email;
                user.PhoneNumber = editUserVM.PhoneNumber;
                user.JobTitle    = editUserVM.JobTitle;
                user.Age         = editUserVM.Age;
                user.ModifiedDate = DateTime.UtcNow;

                IdentityResult result = await _userManager.UpdateAsync(user);

                if (!result.Succeeded)
                {
                    TempData["ErrorMessage"] = string.Join("<br>", result.Errors.Select(e => e.Description));
                    return RedirectToAction("EditUser", new { id = editUserVM.Id });
                }

                TempData["SuccessMessage"] = "User information updated successfully";
                return RedirectToAction("EditUser", new { id = editUserVM.Id });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An unexpected error occurred: " + ex.Message;
                return RedirectToAction("EditUser", new { id = editUserVM.Id });
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        // [Authorize(Policy = "EditUserPolicy")]
        public async Task<IActionResult> LockoutUser(string id)
        {

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                TempData["ErrorMessage"] = $"User with Id={id} was not found.";
                return View("NotFound");
            }

            var currentUser = await _userManager.GetUserAsync(HttpContext.User);
            if (currentUser != null && currentUser.Id == id)
            {
                TempData["ErrorMessage"] = "You cannot lockout the currently logged-in user.";
                return RedirectToAction(nameof(EditUser), new { id = user.Id });
            }

            try
            {
                IdentityResult result;

                bool isCurrentlyLocked =
                    user.LockoutEnd.HasValue &&
                    user.LockoutEnd.Value > DateTimeOffset.UtcNow;

                //isCurrentlyLocked=false سترجع user.LockoutEnd.HasValue=null اذا كانت


                if (isCurrentlyLocked) // في حال المستخدم موقوف
                {
                    result = await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow); // UNLOCK
                }
                else // في حال المستخدم غير موقوف
                {
                    var lockoutEndDate = DateTimeOffset.UtcNow.AddYears(10);
                    result = await _userManager.SetLockoutEndDateAsync(user, lockoutEndDate);
                }

                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = "User lockout status updated successfully.";
                }
                else
                {
                    TempData["ErrorMessage"] = string.Join("<br>", result.Errors.Select(e => e.Description));
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An unexpected error occurred: " + ex.Message;
            }

            return RedirectToAction(nameof(EditUser), new { id = user.Id });
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        //[Authorize(Policy = "EditUserPolicy")]
        public async Task<IActionResult> UserEmailConfirmed(string id, string emailConfirmed)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                TempData["ErrorMessage"] = $"User with Id={id} was not found.";
                return View("NotFound");
            }

            try
            {
                if (emailConfirmed == "Email Confirmed")
                {
                    user.EmailConfirmed = true;
                    var result = await _userManager.UpdateAsync(user);

                    if (result.Succeeded)
                    {
                        TempData["SuccessMessage"] = "User email has been successfully confirmed.";
                    }
                    else
                    {
                        TempData["ErrorMessage"] = string.Join("<br>", result.Errors.Select(e => e.Description));
                    }
                }
                //--------------------------------------------------
                else if (emailConfirmed == "Send confirmation link")
                {
                    var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                    var confirmationLink = Url.Action(
                        "EmailConfirm",
                        "Account",
                        new { userId = user.Id, token },
                        Request.Scheme);

                    string content = ReadHtmlTemplate("ConfirmEmail.html");
                    string subject = "Email Confirmation";
                    content = content.Replace("{Subject}", subject)
                                     .Replace("{UserName}", user.Email)
                                     .Replace("{confirmationLink}", confirmationLink);

                    var message = new Message(new string[] { user.Email }, subject, content, null);

                    try
                    {
                        await _emailSender.SendEmailAsync(message);
                        TempData["SuccessMessage"] = "The confirmation link has been sent successfully.";
                    }
                    catch (Exception ex)
                    {
                        TempData["ErrorMessage"] = $"Failed to send email: {ex.Message}";
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"An unexpected error occurred: {ex.Message}";
            }

            return RedirectToAction(nameof(EditUser), new { id = user.Id });
        }


        [HttpPost]
        //[Authorize(Policy = "EditUserPolicy")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(string id)
        {
            // يجب التحقق من ان جدول الموظف المربوط بجدول اليوزر غير مستعمل في الأخبار
            try
            {
                var user = await _userManager.FindByIdAsync(id);
                if (user == null)
                {
                    TempData["ErrorMessage"] = "The requested user was not found.";
                    return View("NotFound");
                }

                var currentUser = await _userManager.GetUserAsync(HttpContext.User);
                if (currentUser != null && currentUser.Id == id)
                {
                    TempData["ErrorMessage"] = "You cannot delete the currently logged in account.";
                    return RedirectToAction(nameof(EditUser), new { id = user.Id });
                }

                TrashHelper.Log(_db, TrashTypes.User, user.UserName ?? user.Email ?? id, User.Identity?.Name);
                var result = await _userManager.DeleteAsync(user);

                if (result.Succeeded)
                {
                    await _db.SaveChangesAsync();
                    TempData["SuccessMessage"] = "The user has been deleted successfully.";
                    return RedirectToAction(nameof(Index));
                }

                TempData["ErrorMessage"] = string.Join("<br>", result.Errors.Select(e => e.Description));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"An unexpected error occurred: {ex.Message}";
            }

            return RedirectToAction(nameof(EditUser), new { id });
        }



        public async Task<IActionResult> CreateUser()
        {
            //-----AllowAnnonymous- الا في حال الوظائف التي خصصنا لها-Authorize لا داعي لمثل هذه الشروط بسبب وجود---------------------
            {
                //if (_signInManager.IsSignedIn(User) & !User.IsInRole("Admin") & !User.IsInRole("Prog"))
                //{
                //    return RedirectToAction("Home", "Index");
                //}
            }
            //-----------------------------------------------------------------------------------------

            var user = await _userManager.GetUserAsync(User);

            List<IdentityRole> roles;

            bool isProg = user != null && await _userManager.IsInRoleAsync(user, "Prog");

            if (isProg)
            {
                roles = await _roleManager.Roles
                    .Where(r => r.Name != "Employee" && r.Name != "EmployeeRequest")
                    .OrderBy(r => r.Name)
                    .ToListAsync();
            }
            else
            {
                roles = await _roleManager.Roles
                    .Where(r => r.Name != "Prog" && r.Name != "Employee" && r.Name != "EmployeeRequest")
                    .OrderBy(r => r.Name)
                    .ToListAsync();
            }


            ViewData["Roles"] = new SelectList(roles, "Id", "Name");

            return View();
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateUser(CreateUserVM model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateRolesDropdown();
                return View(model);
            }

            var user = new ApplicationUser
            {
                UserName    = model.Email,
                Email       = model.Email,
                FullName    = model.FullName,
                PhoneNumber = model.PhoneNumber,
                JobTitle    = model.JobTitle,
                Age         = 25,
                CreatedDate = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(user);
            if (!result.Succeeded)
            {
                // Identity errors
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);

                return View(model);
            }

            //var password1 = new Password();
            var password = new Password(true, true, true, true, 5); // package PasswordGenerator
            string generatedPassword = password.Next();

            user.PasswordHash = new PasswordHasher<ApplicationUser>()
                .HashPassword(user, generatedPassword);

            var role = await _roleManager.Roles
                            .FirstOrDefaultAsync(r => r.Id == model.RoleId);

            if (role == null)
            {
                TempData["ErrorMessage"] = $"Cannot find Role with Id: '{model.RoleId}'";
                return RedirectToAction("Index", "Roles");
            }

            if (!(await _userManager.AddToRoleAsync(user, role.Name)).Succeeded) // هنا يتم وضع الباسوورد هاش في الجدول اي يتم عمل ابديت للاوبجكت
            {
                TempData["ErrorMessage"] = $"Failed to add user to Role: '{role.Name}'";
                return RedirectToAction("Index", "Roles");
            }

            // Send email
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var confirmationLink = Url.Action("EmailConfirm", "Account",
                              new { userId = user.Id, token }, Request.Scheme);

            string content = ReadHtmlTemplate("ConfirmEmailWithPassword.html")
                            .Replace("{Subject}",           "تفعيل حسابك في منظومة الإدارة القانونية")
                            .Replace("{FullName}",          model.FullName ?? model.Email)
                            .Replace("{UserName}",          model.Email)
                            .Replace("{Password}",          generatedPassword)
                            .Replace("{confirmationLink}",  confirmationLink ?? "#");

            var emailSubject = "🔐 تم إنشاء حسابك — منظومة الإدارة القانونية";
            var message = new Message(new[] { model.Email }, emailSubject, content, null);

            try
            {
                await _emailSender.SendEmailAsync(message);
                TempData["SuccessMessage"] = $"✅ تم إنشاء حساب «{model.FullName ?? model.Email}» بنجاح، وتم إرسال بيانات الدخول وكلمة المرور إلى بريده الإلكتروني.";
            }
            catch (Exception ex)
            {
                // الإيميل فشل — نعرض كلمة المرور مباشرة في الصفحة
                TempData["WarningMessage"] = $"تم إنشاء الحساب بنجاح، لكن <strong>فشل إرسال الإيميل</strong> ({ex.Message}). " +
                                             $"<br/>يرجى تسليم بيانات الدخول يدوياً:" +
                                             $"<br/>📧 الإيميل: <code>{model.Email}</code>" +
                                             $"<br/>🔑 كلمة المرور: <code>{generatedPassword}</code>";
            }

            return RedirectToAction(nameof(Index));
        }

        // ── Helper: إعادة تعبئة Dropdown الأدوار ─────────────────────────────
        private async Task PopulateRolesDropdown()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            bool isProg = currentUser != null && await _userManager.IsInRoleAsync(currentUser, "Prog");

            List<IdentityRole> roles;
            if (isProg)
                roles = await _roleManager.Roles
                    .Where(r => r.Name != "Employee" && r.Name != "EmployeeRequest")
                    .OrderBy(r => r.Name).ToListAsync();
            else
                roles = await _roleManager.Roles
                    .Where(r => r.Name != "Prog" && r.Name != "Employee" && r.Name != "EmployeeRequest")
                    .OrderBy(r => r.Name).ToListAsync();

            ViewData["Roles"] = new SelectList(roles, "Id", "Name");
        }
    }
}
