using LegalDepatment.Classes;
using LegalDepatment.Models.Entities;
using LegalDepatment.Models.Interfaces;
using LegalDepatment.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LegalDepatment.Controllers
{
    [ViewLayout("_LayoutDashboard")]
   // [Authorize(Roles = "Prog,Admin")]
    public class MailController : Controller
    {


        private readonly MailSettings _mailSettings;
        private readonly IWebHostEnvironment _host;
        private readonly IEmailSender _emailSender;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;


        public MailController(MailSettings mailSettings,
                              IWebHostEnvironment host,
                              IEmailSender emailSender,
                       RoleManager<IdentityRole> roleManager,
                        UserManager<ApplicationUser> userManager)

        {
            _mailSettings = mailSettings;
            _host = host;
            _emailSender = emailSender;
            _roleManager = roleManager;
            _userManager = userManager;

        }

        [HttpGet]
        public ActionResult EmailSettings()
        {
            var mailSettings = _mailSettings;
            if (mailSettings == null)
            {
                return View("Notfound");
            }

            return View(mailSettings);
        }


        [HttpGet]
        public IActionResult SendEmail()
        {
            var emailVM = new EmailVM
            {
                MailSettings = _mailSettings
            };

            return View(emailVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> SendEmail(EmailVM emailVM)
        {
            //-------------------------تجهيز التمبلت فقط--------------------------------
            var filePath = _host.WebRootPath + "\\templates" + "\\Email.html";
            StreamReader htmlFile = new StreamReader(filePath);
            string content = htmlFile.ReadToEnd(); // string content1 = "<!DOCTYPE html>\n <html>";
            htmlFile.Close();
            //تم استعماله مرتين: مرة ضمن الرسالة ومرة اخرى في عنوان الايميل ولكنه نفس العنوان// Subject
            content = content.Replace("{Subject}", emailVM.Subject); // يظهر داخل الرسالة
            content = content.Replace("{Content}", emailVM.Content);
            //---------------------------------------------------------

            var message = new Message(new string[] { emailVM.To }, emailVM.Subject, content, emailVM.Attachments);

            try
            {
                await _emailSender.SendEmailAsync(message);
                TempData["SuccessMessage"] = "The email has been sent successfully";
            }
            catch
            {
                ViewBag.errorMessage = "Failed to send email";
                TempData["ErrorMessage"] = "Failed to send email";
            }

            emailVM.MailSettings = _mailSettings;
            return View(emailVM);

        }
    }
}
