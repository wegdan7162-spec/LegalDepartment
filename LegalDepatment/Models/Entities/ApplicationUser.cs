using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace LegalDepatment.Models.Entities
{
    public class ApplicationUser : IdentityUser

    {
        [Range(18, 100)]
        public int Age { get; set; }

        [StringLength(100)]
        public string? FullName { get; set; }

        public JobTitle? JobTitle { get; set; }

        public DateTime? LastAccessTime { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? ModifiedDate { get; set; }

        public bool? Approval { get; set; }


        [ValidateNever]
        public UserProfile? UserProfile { get; set; }

        [ValidateNever]
        public Employee? Employee { get; set; }

        public string JobTitleDisplay =>
            JobTitle.HasValue ? JobTitleHelper.GetDisplayName(JobTitle.Value) : "—";

        public DateTime? LastAccessTimeLocal => LastAccessTime?.ToLocalTime();

        public DateTime CreatedDateLocal => CreatedDate.ToLocalTime();

        public DateTime? ModifiedDateLocal => ModifiedDate?.ToLocalTime();
        public DateTimeOffset? LockoutEndLocal => LockoutEnd?.ToLocalTime();



    }
}
