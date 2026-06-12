namespace LegalDepatment.Models.Entities
{
    /// <summary>جهات الحجز (اسم الحاجز) — قائمة منسدلة في صفحة تسوية الحجوزات</summary>
    public class ReservingParty : BaseEntity
    {
        public string PartyName { get; set; } = string.Empty;
        public string? Notes { get; set; }
    }
}
