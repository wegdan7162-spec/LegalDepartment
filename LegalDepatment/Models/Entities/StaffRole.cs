namespace LegalDepatment.Models.Entities
{
    /// <summary>الدور الوظيفي للموظف في القسم (مدير، مستشار، محامٍ...)</summary>
    public class StaffRole : BaseEntity
    {
        public string RoleName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
