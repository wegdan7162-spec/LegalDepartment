using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LegalDepatment.Models.Entities
{
    public class Department : BaseEntity
    {
        [StringLength(1000, ErrorMessage = "{0} length must be between {2} and {1}.", MinimumLength = 3)]
        public required string Title { get; set; }

        [Required(ErrorMessage = "Details is required")]
        public required string Details { get; set; }

        public string? ImageUrl { get; set; }
        public bool State { get; set; } = true;

        // Navigation Property - Many-to-Many with Subsystem
        [ValidateNever]
        public ICollection<Subsystem> Subsystems { get; set; } = new List<Subsystem>();

        [ValidateNever]
        [NotMapped]
        public IFormFile? File { get; set; }
    }
}
