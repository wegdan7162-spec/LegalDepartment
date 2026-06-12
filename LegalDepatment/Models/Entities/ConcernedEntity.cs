namespace LegalDepatment.Models.Entities
{
    // طبيعة الدعوى سوى كانت فرع او ادارة //
    public class ConcernedEntity:BaseEntity
    {
        public Guid Id { get; set; }
        public string ConcernedEntityName { get; set; }
    }
}
