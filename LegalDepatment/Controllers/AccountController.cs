using LegalDepatment.Classes;
using LegalDepatment.Models.Entities;
using LegalDepatment.Models.Interfaces;
using LegalDepatment.ViewModels.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;

namespace LegalDepatment.Controllers
{
   
        // [AllowAnonymous]//  لآكشن معينة داخل الكونترولر Authorize عند استعماله لايمكن تفعيل
        public class AccountController : BaseController
        {
            private readonly UserManager<ApplicationUser> _userManager;
            private readonly SignInManager<ApplicationUser> _signInManager;
            private readonly IWebHostEnvironment _host;
            private readonly IEmailSender _emailSender;
            private readonly RoleManager<IdentityRole> _roleManager;
            private readonly IUnitOfWork<Employee> _employee;
            private readonly IUnitOfWork<UserProfile> _userProfile;
            private readonly IServiceProvider _serviceProvider;

            public AccountController(
                                     UserManager<ApplicationUser> userManager,
                                     SignInManager<ApplicationUser> signInManager,

                                     RoleManager<IdentityRole> roleManager,

                                     IUnitOfWork<Employee> employee,
                                     IUnitOfWork<UserProfile> userProfile,

                                     IWebHostEnvironment host,
                                     IEmailSender emailSender,
                                     IServiceProvider serviceProvider) : base(host)
            {
                _userManager = userManager;
                _signInManager = signInManager;
                _host = host;
                _emailSender = emailSender;
                _roleManager = roleManager;
                _employee = employee;
                _userProfile = userProfile;
                _serviceProvider = serviceProvider;
            }


            [HttpGet]
            public IActionResult Register()
            {
                return View();
            }


            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Register(RegisterVM registerVM)
            {
                if (ModelState.IsValid)
                {
                    var user = new ApplicationUser
                    {
                        UserName = registerVM.Email,
                        Email = registerVM.Email,
                        Age = registerVM.Age,
                    };

                    var result = await _userManager.CreateAsync(user, registerVM.Password);

                    if (result.Succeeded)
                    {
                        {
                            //------------------------Send email--------------------------------------------
                            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                            var confirmationLink = Url.Action("EmailConfirm", "Account", new { userId = user.Id, token = token }, Request.Scheme);



                            string content = ReadHtmlTemplate("ConfirmEmail.html");
                            string subject = "Email Confirmation";
                            content = content.Replace("{Subject}", subject);
                            content = content.Replace("{UserName}", user.Email);
                            content = content.Replace("{confirmationLink}", confirmationLink);


                            var message = new Message(new string[] { registerVM.Email }, subject, content, null);

                            try
                            {
                                await _emailSender.SendEmailAsync(message);
                                TempData["SuccessMessage"] = "The email has been sent successfully";
                            }
                            catch
                            {
                                TempData["ErrorMessage"] = "Failed to send email";
                                return View(registerVM);
                            }

                            //---------------------------------------------------------------------------------
                        }

                        ViewBag.SuccessTitle = "Email confirmation is required";
                        ViewBag.SuccessMessage = "Please check your email, we sent confirmation link";
                        return View("Result");
                    }

                    foreach (var error in result.Errors)//  summary قائمة الأخطاء التي تظهر في
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                }
                return View(registerVM);
            }




            [AcceptVerbs("Get", "Post")]
            public async Task<IActionResult> IsEmailInUse(string email)
            {
                var user = await _userManager.FindByEmailAsync(email);
                if (user == null)
                {
                    return Json(true);
                }
                else
                {
                    return Json($"The Email:'{email}' is already in use");
                }
            }

            [AllowAnonymous]
            public async Task<IActionResult> EmailConfirm(string userId, string token)
            {
                if (userId == null || token == null)
                {
                    return View(nameof(NotFound));
                }

                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    ViewBag.ErrorMessage = $"Cannot be found user with Id={userId}";
                    return View(nameof(NotFound));
                }

                if (user.EmailConfirmed)
                {
                    ViewBag.ErrorMessage = "You have already verified your email address";
                    return View();
                }

                var result = await _userManager.ConfirmEmailAsync(user, token);
                if (result.Succeeded)
                {
                    var roles = await _userManager.GetRolesAsync(user);
                    if (roles.Count == 0)
                    {
                        //-------------------------Add Role User------------------------------------
                        if (!await _roleManager.RoleExistsAsync("User"))
                        {
                            var userRole = new IdentityRole
                            {
                                Name = "User",
                                ConcurrencyStamp = Guid.NewGuid().ToString()
                            };

                            if (!(await _roleManager.CreateAsync(userRole)).Succeeded)
                            {
                                ViewBag.ErrorMessage = "The Role: '" + userRole.Name + "' failed to be added";
                                return View();
                            }
                        }

                        //-------------------------Add user to Role User---------------------------
                        if (!(await _userManager.AddToRoleAsync(user, "User")).Succeeded)
                        {
                            ViewBag.ErrorMessage = "Cannot add Roles to user";
                            return View();
                        }
                        //--------------------------------------------------------------------------
                    }

                    //------------------------Employee Message----------------------------------
                    bool isEmployee = await _userManager.IsInRoleAsync(user, "EmployeeRequest");
                    if (isEmployee)
                    {
                        ViewBag.Message = "You need the << admin's approval >> to activate your account 'as an employee'";
                        return View();
                    }
                    //------------------------------------------------------------------------


                    return View();
                }

                ViewBag.ErrorMessage = "Email Confirmation failed";
                return View();
            }

            [AllowAnonymous]
            public IActionResult Login()
            {
                if (_signInManager.IsSignedIn(User))
                {
                    return RedirectToAction("Index", "Dashboard");
                }

                return View();

            }


            [AllowAnonymous]
            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Login(LoginVM loginVM)
            {
                if (!ModelState.IsValid) return View(loginVM);

                var user = await _userManager.FindByEmailAsync(loginVM.Email);
                if (user == null)
                {
                    ModelState.AddModelError(string.Empty, "Email Not Found");
                    return View(loginVM);
                }




                if (!await _userManager.IsEmailConfirmedAsync(user)
                    && await _userManager.CheckPasswordAsync(user, loginVM.Password)) // بحيث انه لن يعطي رسالة الكونفيرميد الا اذا كان الاسم والباسوورد صحيحين
                {
                    ViewBag.ErrorTitle = "Login failed";
                    ViewBag.ErrorMessage = "You must have a confirmed email to log on.";
                    return View("Result");
                }


                //var result1 = await _signInManager.PasswordSignInAsync(loginVM.Email, loginVM.Password, loginVM.RememberMe, true);

                var result = await _signInManager.PasswordSignInAsync(user, loginVM.Password, loginVM.RememberMe, true);

                if (result.Succeeded)
                {
                    user.LastAccessTime = DateTime.UtcNow;
                    await _userManager.UpdateAsync(user);

                    if (await _userManager.IsInRoleAsync(user, "Admin"))
                    {
                        return RedirectToAction("Index", "Admin");
                    }

                    if (await _userManager.IsInRoleAsync(user, "Prog"))
                    {
                        //--------------------------------------------------------------
                        {
                            //// المبرمج الرئيسي
                            //if (user.UserName == "Programmer@Gmail.com")
                            //{
                            //    bool claimsOk = await CheckProgClaims(user, loginVM);
                            //    if (!claimsOk)
                            //    {
                            //        ModelState.AddModelError("", "Failed to setup programmer claims.");
                            //        return View("Login", loginVM);
                            //    }
                            //}
                        }
                        //----------------------------------------------------------------
                        return RedirectToAction("Index", "Admin");

                    }

                    if (await _userManager.IsInRoleAsync(user, "SuperAdmin") ||
                        await _userManager.IsInRoleAsync(user, "DepartmentHead") ||
                        await _userManager.IsInRoleAsync(user, "AdministrationManager") ||
                        await _userManager.IsInRoleAsync(user, "GeneralManager"))
                    {
                        return RedirectToAction("Index", "Dashboard");
                    }

                    // العضو القانوني → لوحة تحكم العضو
                    if (await _userManager.IsInRoleAsync(user, "Employee"))
                    {
                        return RedirectToAction("MemberDashboard", "CourtPermissions");
                    }

                    // المستخدم العادي → لوحة التحكم
                    return RedirectToAction("Index", "Dashboard");
                }

                if (result.IsLockedOut)
                {
                    if (user.LockoutEnd.HasValue
                        && user.LockoutEnd.Value.Year > DateTimeOffset.UtcNow.Year)
                    {
                        ViewBag.ErrorTitle = "Login failed";
                        ViewBag.ErrorMessage = $"The user '{loginVM.Email}' is locke out from Administrator.";
                        return View("Result");
                    }
                    else
                    {
                        ViewBag.ErrorTitle = "Login failed";
                        ViewBag.ErrorMessage = $"You made 5 wrong attempts. The user '{loginVM.Email}' is locked, try again after 15 minutes.";
                        ViewBag.ResetPassword = "Reset Password";
                        return View("Result");
                    }
                }

                ModelState.AddModelError(string.Empty, "Invalid login attempt");
                return View(loginVM);
            }


            [Authorize] // سيحوله الى Login
            public async Task<IActionResult> Logout()
            {
                await _signInManager.SignOutAsync();
                return RedirectToAction("Index", "Home");
            }


            [Authorize]
            public async Task<IActionResult> UserProfile(string userId)
            {
                if (userId == null)
                    return View("NotFound");

                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                    return View("NotFound");

                ViewBag.Email = user.Email;

                //var userProfile1 = await _userProfile.Repository.GetWhere(p => p.UserId == userId).Include(u => u.ApplicationUser).FirstOrDefaultAsync(); //  يمكن تضمين المستخدم لكن في حال يوجد بروفايل له اي في التعديل وليس في الاضافة

                var userProfile = await _userProfile.Repository.GetWhere(p => p.UserId == userId).FirstOrDefaultAsync();

                return View(userProfile);

            }


            [HttpPost]
            [ValidateAntiForgeryToken]
            [Authorize]
            public async Task<IActionResult> UserProfile(UserProfile userProfile, string gender, string? isImg1)
            {
                string? displayName = await _userProfile.Repository
                                 .GetWhere(u => u.DisplayName == userProfile.DisplayName
                                 && u.Id != userProfile.Id)
                                 .Select(n => n.DisplayName)
                                 .FirstOrDefaultAsync();

                if (displayName != null)
                {
                    TempData["ErrorMessage"] = "The display name is reserved";
                    return View(userProfile);
                }

                userProfile.ImageUrl = UploadFile("UsersProfile", userProfile.Image, userProfile.ImageUrl, isImg1);

                try
                {
                    userProfile.Gender = Convert.ToBoolean(gender);
                    if (userProfile.Id == Guid.Empty)
                    {
                        _userProfile.Repository.Insert(userProfile);
                    }
                    else
                    {
                        userProfile.Modified = DateTime.UtcNow;
                        _userProfile.Repository.Update(userProfile);
                    }

                    await _userProfile.SaveAsync();
                }
                catch
                {
                    return View("Error");
                }


                TempData["SuccessMessage"] = "Saved successfully";
                //return View(userProfile);
                return RedirectToAction("UserProfile", new { userId = userProfile.UserId });
            }


            [AcceptVerbs("Get", "Post")]
            public async Task<IActionResult> IsDisplayNameInUse(string displayName, Guid id)
            {
                var name = await _userProfile.Repository
                                 .GetWhere(u => u.DisplayName == displayName
                                  & u.Id != id)
                                 .Select(n => n.DisplayName)
                                 .FirstOrDefaultAsync();

                if (name == null)
                {
                    return Json(true);
                }
                else
                {
                    return Json($"The display name:'{name}' is already in use");
                }
            }

            [AllowAnonymous]
            public IActionResult ForgotPassword()
            {
                if (_signInManager.IsSignedIn(User))
                    return RedirectToAction("Index", "Dashboard");

                return View();
            }

            [AllowAnonymous]
            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> ForgotPassword(ForgotPasswordVM model)
            {
                if (!ModelState.IsValid) return View(model);

                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user == null)
                {
                    ViewBag.ErrorTitle = "Failed Reset password";
                    ViewBag.ErrorMessage = "We cannot find the email, please check your email spelling ";
                    return View("Result");
                }

                if (!await _userManager.IsEmailConfirmedAsync(user))
                {
                    ViewBag.ErrorTitle = "Failed Reset password";
                    ViewBag.ErrorMessage = "Your account needs to be Email Confirmation";
                    return View("Result");
                }

                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var passwordResetLink = Url.Action("ResetPassword", "Account", new { email = model.Email, token = token }, Request.Scheme);
                //------------------send email-----------------------------------

                string content = ReadHtmlTemplate("ForgotPassword.html");

                var subject = "Forgot password";
                content = content.Replace("{Subject}", subject);
                content = content.Replace("{UserName}", model.Email);
                content = content.Replace("{passwordResetLink}", passwordResetLink);

                var message = new Message(new string[] { model.Email }, subject, content, null);
                try
                {
                    await _emailSender.SendEmailAsync(message);
                }
                catch
                {
                    ViewBag.ErrorTitle = "Reset password Error";
                    ViewBag.ErrorMessage = "Failed to send email";
                    return View("Error");
                }
                //-------------------------------------------------------

                TempData["SuccessTitle"] = "Reset password";
                TempData["SuccessMessage"] = "sending email";

                ViewBag.SuccessTitle = "Reset password";
                ViewBag.SuccessMessage = "Please check your email, The link of reset password has been sent to your email";
                return View("Result");

            }


            [AllowAnonymous]
            public IActionResult ResetPassword(string token, string email)
            {
                if (token == null || email == null)
                    ModelState.AddModelError(string.Empty, "Invalid password reset link");


                return View();
            }



            [AllowAnonymous]
            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> ResetPassword(ResetPasswordVM model)
            {
                if (!ModelState.IsValid)
                    return View(model);

                if (string.IsNullOrEmpty(model.Email) || string.IsNullOrEmpty(model.Token))
                {
                    ModelState.AddModelError("", "Invalid password reset request.");
                    return View(model);
                }

                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user == null)
                {
                    ViewBag.ErrorTitle = "Failed Reset Password";
                    ViewBag.ErrorMessage = "Account not found.";
                    return View("Result");
                }

                var result = await _userManager.ResetPasswordAsync(user, model.Token, model.Password);

                if (result.Succeeded)
                {
                    ViewBag.SuccessTitle = "Password Reset";
                    ViewBag.SuccessMessage = "Your password has been reset successfully.";
                    return View("Result");
                }

                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);

                return View(model);
            }


            [Authorize]
            public IActionResult ChangePassword()
            {
                return View();
            }


            [HttpPost]
            [ValidateAntiForgeryToken]
            [Authorize]
            public async Task<IActionResult> ChangePassword(ChangePasswordVM model)
            {
                if (!ModelState.IsValid)
                    return View(model);

                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    TempData["ErrorTitle"] = "User Not Found";
                    TempData["ErrorMessage"] = "Your session has expired. Please log in again.";
                    return RedirectToAction("Login", "Account");
                }

                var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
                if (result.Succeeded)
                {
                    await _signInManager.RefreshSignInAsync(user);

                    TempData["SuccessTitle"] = "Password Updated";
                    TempData["SuccessMessage"] = "Your password has been changed successfully.";

                    ViewData["SuccessTitle"] = "Password Updated";
                    ViewData["SuccessMessage"] = "Your password has been changed successfully.";

                    return View("Result");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                return View(model);
            }


            [AllowAnonymous]
            public IActionResult AccessDenied(string message)
            {
                ViewBag.Message = message;
                return View();
            }
        }
}
