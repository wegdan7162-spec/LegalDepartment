using System.ComponentModel.DataAnnotations;

namespace LegalDepatment.Models.Entities
{
    public class SiteState : BaseEntity
    {
        [Display(Name = "Site State")]
        public bool State { get; set; }


        [Required(ErrorMessage = "رسالة إغلاق الموقع مطلوبة")]
        [Display(Name = "رسالة إغلاق المنظومة")]
        public required string ClosingMessage { get; set; }


    }
}
