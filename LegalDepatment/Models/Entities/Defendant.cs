namespace LegalDepatment.Models.Entities
{
    /// <summary>المدعى عليه</summary>
    public class Defendant : BaseEntity
    {
        public string DefendantName { get; set; } = string.Empty;
    }
}
