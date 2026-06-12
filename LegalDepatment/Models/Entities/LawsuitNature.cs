namespace LegalDepatment.Models.Entities
{
    /// <summary>طبائع الدعاوى — قائمة منسدلة في صفحة تسوية الحجوزات</summary>
    public class LawsuitNature : BaseEntity
    {
        public string NatureName { get; set; } = string.Empty;
        public string? Notes { get; set; }
    }
}
