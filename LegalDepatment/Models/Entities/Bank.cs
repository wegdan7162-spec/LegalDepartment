namespace LegalDepatment.Models.Entities
{
    public class Bank : BaseEntity
    {
        public string BankName { get; set; } = string.Empty;

        /// <summary>كود المصرف (مثال: الجمهورية = 001)</summary>
        public string? Code { get; set; }

        /// <summary>فروع المصرف</summary>
        public ICollection<BankBranch> Branches { get; set; } = new List<BankBranch>();
    }
}
