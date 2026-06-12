using LegalDepatment.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace LegalDepatment.ViewModels.Identity
{
    public class CreateUserVM
    {
        [Required(ErrorMessage = "الاسم الكامل مطلوب")]
        [StringLength(100)]
        [Display(Name = "الاسم الكامل")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
        [DataType(DataType.EmailAddress)]
        [Remote(action: "IsEmailInUse", controller: "Account")]
        [Display(Name = "البريد الإلكتروني")]
        public string Email { get; set; } = string.Empty;

        [Phone]
        [StringLength(20)]
        [Display(Name = "رقم الهاتف")]
        public string? PhoneNumber { get; set; }

        [Required(ErrorMessage = "الوظيفة مطلوبة")]
        [Display(Name = "الوظيفة")]
        public JobTitle JobTitle { get; set; }

        [ValidateNever]
        public List<IdentityRole> Roles { get; set; } = new();

        [Required(ErrorMessage = "الدور مطلوب")]
        [Display(Name = "الدور")]
        public string RoleId { get; set; } = string.Empty;
    }
}
