namespace LegalDepatment.Models.Entities
{
    /// <summary>محامي خاص (خارجي)</summary>
    public class PrivateLawyer : BaseEntity
    {
        public string LawyerName { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Specialization { get; set; }
        public string? LicenseNumber { get; set; }
        public string? Notes { get; set; }
    }
}
