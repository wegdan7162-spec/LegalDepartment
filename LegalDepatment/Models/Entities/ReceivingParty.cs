namespace LegalDepatment.Models.Entities
{
    /// <summary>الجهات المستلِمة (بريد صادر)</summary>
    public class ReceivingParty : BaseEntity
    {
        public string PartyName { get; set; } = string.Empty;
        public string? Notes { get; set; }
    }
}
