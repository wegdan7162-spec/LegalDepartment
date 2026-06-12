using LegalDepatment.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace LegalDepatment.ViewModels.Identity
{
    public class EditUserVM
    {
        public EditUserVM()
        {
            Roles = new List<string>();
            Claims = new List<string>();
        }

        public string Id { get; set; } = string.Empty;

        // -------- Basic User Info ---------
        [Required(ErrorMessage = "الاسم الكامل مطلوب")]
        [StringLength(100)]
        [Display(Name = "الاسم الكامل")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
        [EmailAddress]
        [Display(Name = "البريد الإلكتروني")]
        public string Email { get; set; } = string.Empty;

        [Phone]
        [StringLength(20)]
        [Display(Name = "رقم الهاتف")]
        public string? PhoneNumber { get; set; }

        [Display(Name = "الوظيفة")]
        public JobTitle? JobTitle { get; set; }

        public int Age { get; set; }
        public string? DisplayName { get; set; }

        // ------------ Lockout ----------------
        public DateTimeOffset? LockoutEnd { get; set; }
        public bool EmailConfirmed { get; set; }

        // ------------- System Tracking ----------------
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public DateTime? LastAccessTime { get; set; }

        // ---------------- Roles & Claims ----------------
        public List<string> Roles { get; set; }
        public List<string> Claims { get; set; }

        // ---------------- Local-Time Display ----------------
        public DateTime CreatedDateLocalTime => CreatedDate.ToLocalTime();
        public DateTime? ModifiedDateLocalTime => ModifiedDate?.ToLocalTime();
        public DateTime? LastAccessTimeLocalTime => LastAccessTime?.ToLocalTime();
        public DateTimeOffset? LockoutEndTimeLocalTime => LockoutEnd?.ToLocalTime();
    }
}
