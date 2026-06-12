using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace LegalDepatment.Models.Entities
{
    public class LegalDivision : BaseEntity
    {
        public string DivisionName { get; set; } = string.Empty;

        /// <summary>المحكمة التي تتبعها الدائرة (اختياري)</summary>
        public Guid? CourtId { get; set; }

        [ValidateNever]
        public Court? Court { get; set; }
    }
}
