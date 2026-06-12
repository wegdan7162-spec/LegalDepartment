namespace LegalDepatment.Models.Entities
{
    public class Attachment : BaseEntity
    {
        public string EntityType { get; set; } = string.Empty;  // "Court", "Branch", "Lawyer" ...
        public Guid EntityId { get; set; }
        public string OriginalName { get; set; } = string.Empty;
        public string StoredName { get; set; } = string.Empty;   // GUID-based stored filename
        public string ContentType { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public string? UploadedByUserId { get; set; }
    }
}
