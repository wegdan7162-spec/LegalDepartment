using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace LegalDepatment.Models.Entities
{
    public class Subsystem : BaseEntity
    {
        [MaxLength(50)]
        [MinLength(3)]
        [Remote(action: "NameExists", controller: "Subsystem")]
        public required string Name { get; set; }

        // Navigation Property - Many-to-Many with Department
        [ValidateNever]
        public ICollection<Department> Departments { get; set; } = new List<Department>();
    }
}
