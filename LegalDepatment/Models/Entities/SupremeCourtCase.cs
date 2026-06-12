using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LegalDepatment.Models.Entities
{
    public class SupremeCourtCase : BaseEntity
    {
        [Required]
        public string IncidentNumber { get; set; } = string.Empty;
        public string? CassationNumber { get; set; }
        public string? AppealCaseNumber { get; set; }
        public DateTime RegistrationDate { get; set; } = DateTime.Today;

        public Guid? BranchId { get; set; }
        [ValidateNever] public Branch? Branch { get; set; }

        public Guid? CourtId { get; set; }
        [ValidateNever] public Court? Court { get; set; }

        // ── المحامي الخاص (بدل العضو القانوني) ─────────────────
        public Guid? PrivateLawyerId { get; set; }
        [ValidateNever] public PrivateLawyer? PrivateLawyer { get; set; }

        // ── المدعي ─────────────────────────────────────────────
        public Guid? PlaintiffId { get; set; }
        [ValidateNever] public Plaintiff? Plaintiff { get; set; }

        [ValidateNever]
        public string PlaintiffName { get; set; } = string.Empty;

        // ── المدعى عليه ─────────────────────────────────────────
        public Guid? DefendantId { get; set; }
        [ValidateNever] public Defendant? Defendant { get; set; }

        [ValidateNever]
        public string? DefendantName { get; set; }

        public string? PrimaryLawsuitNumber { get; set; }
        public string? CaseType { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? ClaimAmount { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? JudgmentAmount { get; set; }

        public DateTime? NextHearingDate { get; set; }
        public string? LastHearingResult { get; set; }
        public string? VerdictType { get; set; }
        public string Status { get; set; } = "نشطة";
        public string? Notes { get; set; }
    }
}
