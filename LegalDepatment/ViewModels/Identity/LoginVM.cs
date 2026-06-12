using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace LegalDepatment.ViewModels.Identity
{
    public class LoginVM
    {
        [EmailAddress]
       // [Remote(action: "IsEmailInUse", controller: "Account")]
        public required string Email { get; set; }

        [DataType(DataType.Password)]
        public required string Password { get; set; }

        [Display(Name = "Remember me")]
        public bool RememberMe { get; set; } = true;

    }
}
