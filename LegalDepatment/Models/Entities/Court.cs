namespace LegalDepatment.Models.Entities
{
    public class Court : BaseEntity
    {
        public Guid Id { get; set; }
        public string CourtName { get; set; } = string.Empty;
    }
}
