namespace LegalDepatment.Models.Entities
{
    /// <summary>الجهات المرسِلة (بريد وارد)</summary>
    public class SendingParty : BaseEntity
    {
        public string PartyName { get; set; } = string.Empty;
        public string? Notes { get; set; }
    }
}
