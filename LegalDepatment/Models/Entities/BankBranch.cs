namespace LegalDepatment.Models.Entities
{
    /// <summary>فروع المصارف (مثال: الجمهورية ← الفرع الرئيسي / فرع المقريف / فرع غرب طرابلس)</summary>
    public class BankBranch : BaseEntity
    {
        public Guid BankId { get; set; }
        public Bank? Bank { get; set; }

        public string BranchName { get; set; } = string.Empty;

        /// <summary>كود الفرع (مثال: المقريف = 00121)</summary>
        public string? Code { get; set; }

        public string? Notes { get; set; }
    }
}
