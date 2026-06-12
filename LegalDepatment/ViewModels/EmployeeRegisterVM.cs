using LegalDepatment.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace LegalDepatment.ViewModels
{
    public class EmployeeRegisterVM
    {
        [DataType(DataType.EmailAddress)]
        [Remote(action: "IsEmailInUse", controller: "Account")]
        public required string Email { get; set; }

        [DataType(DataType.Password)]
        public required string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare("Password", ErrorMessage = "Password and confirmation password do not mutch")]
        public required string ConfirmPassword { get; set; }

        [Range(18, 100)]
        public int Age { get; set; }
        public Employee Employee { get; set; }

    }
}
