using System.ComponentModel.DataAnnotations;

namespace LegalDepatment.ViewModels.Identity
{
    public class ForgotPasswordVM
    {
        [EmailAddress]
        public required string Email { get; set; }

    }
}
