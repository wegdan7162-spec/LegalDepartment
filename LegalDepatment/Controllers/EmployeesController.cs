using LegalDepatment.Classes;
using LegalDepatment.Models;
using LegalDepatment.Models.Entities;
using LegalDepatment.Models.Interfaces;
using LegalDepatment.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PasswordGenerator;

namespace LegalDepatment.Controllers
{
  //  [Authorize(Roles = "Prog,Admin")]
    [ViewLayout("_LayoutDashboard")]
    public class EmployeesController : BaseController
    {

        private readonly IUnitOfWork<Employee> _employee;
        private readonly IEmailSender _emailSender;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;

        public EmployeesController(IUnitOfWork<Employee> employee,
                                   IWebHostEnvironment host,
                                   IEmailSender emailSender,
                                   UserManager<ApplicationUser> userManager,
                                   SignInManager<ApplicationUser> signInManager,
                                   RoleManager<IdentityRole> roleManager,
                                   ApplicationDbContext context) : base(host)
        {
            _employee = employee;
            _emailSender = emailSender;
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _context = context;
        }




        public async Task<IActionResult> Index()
        {
            var employees = await _employee.Repository
                                           .GetAll()
                                           .Include(e => e.ApplicationUser)
                                           .OrderByDescending(u => u.Created)
                                           .ToListAsync();

            return View(employees);
        }

        [HttpGet]
        public IActionResult CreateEmployee()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateEmployee(CreateEmployeeVM model)
        {
            if (!ModelState.IsValid)
                return View(model);



            using var transaction = await _context.Database.BeginTransactionAsync();


            // ---------------- Create User ----------------
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                Age = model.Age,
                Approval = false,
                CreatedDate = DateTime.UtcNow
            };

            var passwordGenerator = new Password(true, true, true, false, 5);
            var generatedPassword = passwordGenerator.Next();

            var result = await _userManager.CreateAsync(user, generatedPassword);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);

                return View(model);
            }

            // ---------------- Create Employee ----------------
            var employee = new Employee
            {
                Name = model.Employee.Name,
                WorkPhone = model.Employee.WorkPhone,
                Address = model.Employee.Address,
                YearsOfExperience = model.Employee.YearsOfExperience,
                Specialization = model.Employee.Specialization,
                Bio = model.Employee.Bio,
                UserId = user.Id,
                Created = DateTime.UtcNow
            };

            try
            {
                _employee.Repository.Insert(employee);
                await _employee.SaveAsync();
            }
            catch
            {
                TempData["ErrorMessage"] = "Failed to create employee profile";
                return View("Error");
            }

            // ---------------- Role Handling ----------------
            const string EmployeeRequestRole = "EmployeeRequest";

            if (!await _roleManager.RoleExistsAsync(EmployeeRequestRole))
            {
                await _roleManager.CreateAsync(new IdentityRole(EmployeeRequestRole));
            }

            await _userManager.AddToRoleAsync(user, EmployeeRequestRole);

            // ---------------- Email Confirmation ----------------
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var confirmationLink = Url.Action(
                "EmailConfirm",
                "Account",
                new { userId = user.Id, token },
                Request.Scheme
            );

            string content = ReadHtmlTemplate("ConfirmEmailWithPassword.html")
                .Replace("{Subject}", "Email Confirmation")
                .Replace("{UserName}", model.Email)
                .Replace("{Password}", generatedPassword)
                .Replace("{confirmationLink}", confirmationLink);

            var message = new Message(new[] { model.Email }, "Email Confirmation", content, null);

            try
            {
                await _emailSender.SendEmailAsync(message);
                await transaction.CommitAsync();

                TempData["SuccessMessage"] = "Employee created and email sent successfully";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                TempData["ErrorMessage"] = "An unexpected error occurred";
                return View(model);
            }
        }

        public async Task<IActionResult> EditEmployee(Guid? id)
        {
            if (id == null)
                return View("NotFound");

            var employee = await _employee.Repository
                .GetWhere(e => e.Id == id)
                .Include(e => e.ApplicationUser)
                .FirstOrDefaultAsync();

            if (employee == null)
            {
                ViewBag.ErrorMessage = $"Cannot be found employee with Id = {id}";
                return View("NotFound");
            }

            return View(employee);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditEmployee([Bind("Id,Name,WorkPhone,Address,YearsOfExperience,Specialization,Bio,UserId,Created")] Employee employee)
        {
            // إعادة ربط ApplicationUser حتى لا يكون null عند الرجوع للفيو
            var applicationUser = await _userManager.FindByIdAsync(employee.UserId);
            if (applicationUser == null)
                return View("NotFound");

            employee.ApplicationUser = applicationUser;
            //----------------------------------------------------------


            if (!ModelState.IsValid)
                return View(employee);


            bool nameExists = await _employee.Repository
                .GetWhere(e => e.Id != employee.Id && e.Name == employee.Name)
                .AnyAsync();

            if (nameExists)
            {
                ModelState.AddModelError("Name", "The employee name already exists");
                return View(employee);
            }

            try
            {
                employee.Modified = DateTime.UtcNow;
                _employee.Repository.Update(employee);
                await _employee.SaveAsync();
            }
            catch
            {
                return View("Error");
            }

            TempData["SuccessMessage"] = "Saved successfully";
            return RedirectToAction(nameof(EditEmployee), new { id = employee.Id });
        }



        public async Task<IActionResult> ChangeEmployeeApproval(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return View("NotFound");

            var user = await _userManager.Users
                .Include(u => u.Employee)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                return View("NotFound");


            user.Approval = !user.Approval;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                TempData["ErrorMessage"] = result.Errors.FirstOrDefault()?.Description;
                return RedirectAfterApproval(user);
            }

            if (user.Approval == true)
            {
                if (!await _roleManager.RoleExistsAsync("Employee"))
                    await _roleManager.CreateAsync(new IdentityRole("Employee"));

                if (!await _userManager.IsInRoleAsync(user, "Employee"))
                {
                    if (!(await _userManager.AddToRoleAsync(user, "Employee")).Succeeded)
                    {
                        TempData["ErrorMessage"] = "Failed to add user to Employee role";
                        return View("Error");
                    }
                }

                if (await _userManager.IsInRoleAsync(user, "EmployeeRequest"))
                    await _userManager.RemoveFromRoleAsync(user, "EmployeeRequest");

                TempData["SuccessMessage"] = "Approval has been given to the employee";
            }
            else
            {

                if (!await _roleManager.RoleExistsAsync("EmployeeRequest"))
                    await _roleManager.CreateAsync(new IdentityRole("EmployeeRequest"));

                if (!await _userManager.IsInRoleAsync(user, "EmployeeRequest"))
                {
                    if (!(await _userManager.AddToRoleAsync(user, "EmployeeRequest")).Succeeded)
                    {
                        TempData["ErrorMessage"] = "Failed to add user to EmployeeRequest role";
                        return View("Error");
                    }
                }

                if (await _userManager.IsInRoleAsync(user, "Employee"))
                    await _userManager.RemoveFromRoleAsync(user, "Employee");

                TempData["SuccessMessage"] = "Approval has been removed from the employee";
            }

            return RedirectAfterApproval(user);
        }


        private IActionResult RedirectAfterApproval(ApplicationUser user)
        {
            var referer = HttpContext.Request.Headers["Referer"].ToString(); // جلب اللنك الكامل للصفحة السابقة التي تم الاستدعاء منها

            if (!string.IsNullOrEmpty(referer) 
                   && referer.Contains("EditEmployee"))
            {
                return RedirectToAction("EditEmployee", new { id = user.Employee.Id });
            }

            return RedirectToAction("Index");
        }


    }
}
