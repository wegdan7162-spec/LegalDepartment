using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace LegalDepatment.Models.Entities
{
    /// <summary>سجل البريد الوارد والصادر</summary>
    public class MailRecord : BaseEntity
    {
        public string MailNumber { get; set; } = string.Empty;
        public DateTime MailDate { get; set; } = DateTime.Today;

        /// <summary>وارد / صادر</summary>
        public string Direction { get; set; } = "وارد";

        public string Subject { get; set; } = string.Empty;

        /// <summary>الجهة المرسِلة (للبريد الوارد)</summary>
        public Guid? SendingPartyId { get; set; }
        [ValidateNever]
        public SendingParty? SendingParty { get; set; }

        /// <summary>الجهة المستلِمة (للبريد الصادر)</summary>
        public Guid? ReceivingPartyId { get; set; }
        [ValidateNever]
        public ReceivingParty? ReceivingParty { get; set; }

        public string? HandledBy { get; set; }
        public string? Notes { get; set; }

        // للتوافق مع البيانات القديمة — يُستخدم إذا لم يُختر من القائمة
        public string? FromTo { get; set; }
    }
}
