namespace LegalDepatment.Models.Entities
{
    /// <summary>سجل الوثائق والمستندات القانونية</summary>
    public class DocumentRecord : BaseEntity
    {
        public string DocumentNumber { get; set; } = string.Empty;
        public DateTime DocumentDate { get; set; } = DateTime.Today;
        public string Title { get; set; } = string.Empty;
        public string? DocumentType { get; set; }
        public string? IssuingAuthority { get; set; }
        public string? Notes { get; set; }
    }
}
