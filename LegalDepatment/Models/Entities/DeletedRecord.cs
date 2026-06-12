namespace LegalDepatment.Models.Entities
{
    public class DeletedRecord : BaseEntity
    {
        public string EntityType { get; set; } = string.Empty;   // نوع السجل
        public string EntityName { get; set; } = string.Empty;   // اسم/وصف السجل
        public string? DeletedBy { get; set; }                    // حذف بواسطة
        public DateTime DeletedAt { get; set; } = DateTime.UtcNow;
        public string? Reason { get; set; }                       // سبب الحذف
    }
}
