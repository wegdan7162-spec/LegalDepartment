namespace LegalDepatment.Models.Entities
{
    public class LegalOpinion : BaseEntity
    {
        public string OpinionNumber { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string? RequestingParty { get; set; }
        public DateTime RequestDate { get; set; } = DateTime.UtcNow;
        public DateTime? OpinionDate { get; set; }
        public string? PreparedBy { get; set; }
        public string? Content { get; set; }
        public string Status { get; set; } = "جديد";
    }
}
