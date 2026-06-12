using LegalDepatment.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LegalDepatment.Models
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Contact> Contacts { get; set; }
        public DbSet<Subsystem> Subsystems { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<SiteInfo> SiteInfos { get; set; }
        public DbSet<SiteState> SiteStates { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Court> Courts { get; set; }
        public DbSet<Lawyer> Lawyers { get; set; }
        public DbSet<Plaintiff> Plaintiffs { get; set; }
        public DbSet<ConcernedEntity> ConcernedEntities { get; set; }

        public DbSet<Lawsuit> Lawsuits { get; set; }
        public DbSet<LegalDivision> LegalDivisions { get; set; }
        public DbSet<Bank> Banks { get; set; }
        public DbSet<Defendant> Defendants { get; set; }
        public DbSet<LegalMember> LegalMembers { get; set; }
        public DbSet<MemberCourtDivision> MemberCourtDivisions { get; set; }
        public DbSet<SessionAttendance> SessionAttendances { get; set; }
        public DbSet<PrivateLawyer> PrivateLawyers { get; set; }
        public DbSet<StaffRole> StaffRoles { get; set; }
        public DbSet<Treasury> Treasuries { get; set; }
        public DbSet<Consultation> Consultations { get; set; }
        public DbSet<DocumentRecord> DocumentRecords { get; set; }
        public DbSet<MailRecord> MailRecords { get; set; }
        public DbSet<SendingParty> SendingParties { get; set; }
        public DbSet<ReceivingParty> ReceivingParties { get; set; }
        public DbSet<ReservingParty> ReservingParties { get; set; }
        public DbSet<LawsuitNature> LawsuitNatures { get; set; }
        public DbSet<BankBranch> BankBranches { get; set; }
        public DbSet<Attachment> Attachments { get; set; }

        public DbSet<UserProfile> UserProfiles { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<NotificationUser> NotificationUsers { get; set; }

        public DbSet<LegalOpinion> LegalOpinions { get; set; }
        public DbSet<LegalDecision> LegalDecisions { get; set; }
        public DbSet<Contract> Contracts { get; set; }
        public DbSet<DeletedRecord> DeletedRecords { get; set; }
        public DbSet<LibraryItem> LibraryItems { get; set; }

        // ── السجلات الجديدة ──────────────────────────────────────
        public DbSet<AnnouncedSession> AnnouncedSessions { get; set; }
        public DbSet<ExecutedJudgment> ExecutedJudgments { get; set; }
        public DbSet<CompanyVerdict> CompanyVerdicts { get; set; }

        // ── القضايا والتسويات ─────────────────────────────────────
        public DbSet<AppealCase> AppealCases { get; set; }
        public DbSet<SupremeCourtCase> SupremeCourtCases { get; set; }
        public DbSet<ReservationSettlement> ReservationSettlements { get; set; }
        public DbSet<CaseManagementFee> CaseManagementFees { get; set; }
        public DbSet<PrivateLawyerFee>   PrivateLawyerFees   { get; set; }
        public DbSet<PrivateLawyerCase>  PrivateLawyerCases  { get; set; }

        // ── إذن المحكمة ──────────────────────────────────────────
        public DbSet<CourtPermission>   CourtPermissions   { get; set; }
        public DbSet<AttendanceExitLog> AttendanceExitLogs { get; set; }
        public DbSet<MemberFileSession> MemberFileSessions { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.ConfigureWarnings(w =>
                w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ============================================
            // DEFAULT GUID VALUES
            // ============================================
            modelBuilder.Entity<Contact>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<Subsystem>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<SiteInfo>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<SiteState>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<Branch>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<Court>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<Lawyer>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<Plaintiff>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<ConcernedEntity>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<UserProfile>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<Employee>().Property(x => x.Id).HasDefaultValueSql("NEWID()");

            // ============================================
            // NOTIFICATIONS
            // ============================================
            modelBuilder.Entity<Notification>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<Lawsuit>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<LegalDivision>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<Bank>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<Defendant>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<LegalMember>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<MemberCourtDivision>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<SessionAttendance>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<PrivateLawyer>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<StaffRole>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<Treasury>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<Treasury>().Property(x => x.CheckAmount).HasColumnType("decimal(18,3)");
            modelBuilder.Entity<Consultation>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<DocumentRecord>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<MailRecord>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<Attachment>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<LegalOpinion>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<LegalDecision>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<Contract>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<DeletedRecord>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<Contract>().Property(x => x.Value).HasColumnType("decimal(18,3)");
            modelBuilder.Entity<AnnouncedSession>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<AnnouncedSession>().Property(x => x.JudgmentAmount).HasColumnType("decimal(18,3)");
            modelBuilder.Entity<ExecutedJudgment>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<ExecutedJudgment>().Property(x => x.JudgmentAmount).HasColumnType("decimal(18,3)");
            modelBuilder.Entity<CompanyVerdict>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<CompanyVerdict>().Property(x => x.JudgmentAmount).HasColumnType("decimal(18,3)");
            modelBuilder.Entity<AppealCase>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<AppealCase>().Property(x => x.ClaimAmount).HasColumnType("decimal(18,3)");
            modelBuilder.Entity<AppealCase>().Property(x => x.JudgmentAmount).HasColumnType("decimal(18,3)");
            modelBuilder.Entity<SupremeCourtCase>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<SupremeCourtCase>().Property(x => x.ClaimAmount).HasColumnType("decimal(18,3)");
            modelBuilder.Entity<SupremeCourtCase>().Property(x => x.JudgmentAmount).HasColumnType("decimal(18,3)");
            modelBuilder.Entity<ReservationSettlement>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<ReservationSettlement>().Property(x => x.ReservationAmount).HasColumnType("decimal(18,3)");
            modelBuilder.Entity<ReservationSettlement>().Property(x => x.SettledAmount).HasColumnType("decimal(18,3)");
            modelBuilder.Entity<CaseManagementFee>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<CaseManagementFee>().Property(x => x.AppealFees).HasColumnType("decimal(18,3)");
            modelBuilder.Entity<CaseManagementFee>().Property(x => x.SupremeFees).HasColumnType("decimal(18,3)");
            modelBuilder.Entity<PrivateLawyerFee>().Property(x => x.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<PrivateLawyerFee>().Property(x => x.TotalFees).HasColumnType("decimal(18,3)");
            modelBuilder.Entity<PrivateLawyerFee>().Property(x => x.PaidAmount).HasColumnType("decimal(18,3)");
            modelBuilder.Entity<PrivateLawyerFee>().Property(x => x.JudgmentAmount).HasColumnType("decimal(18,3)");

            // ── إذن المحكمة ──────────────────────────────────
            modelBuilder.Entity<CourtPermission>(b =>
            {
                b.Property(x => x.Id).HasDefaultValueSql("NEWID()");

                b.HasOne(x => x.LegalMember)
                    .WithMany()
                    .HasForeignKey(x => x.LegalMemberId)
                    .OnDelete(DeleteBehavior.Restrict);

                b.HasOne(x => x.Court)
                    .WithMany()
                    .HasForeignKey(x => x.CourtId)
                    .OnDelete(DeleteBehavior.Restrict);

                b.HasOne(x => x.Lawsuit)
                    .WithMany()
                    .HasForeignKey(x => x.LawsuitId)
                    .OnDelete(DeleteBehavior.SetNull);

                b.HasOne(x => x.HeadReviewer)
                    .WithMany()
                    .HasForeignKey(x => x.HeadReviewerId)
                    .OnDelete(DeleteBehavior.SetNull);

                b.HasOne(x => x.ManagerReviewer)
                    .WithMany()
                    .HasForeignKey(x => x.ManagerReviewerId)
                    .OnDelete(DeleteBehavior.SetNull);

                b.HasOne(x => x.CreatedByUser)
                    .WithMany()
                    .HasForeignKey(x => x.CreatedByUserId)
                    .OnDelete(DeleteBehavior.SetNull);

                b.HasOne(x => x.AttendanceExitLog)
                    .WithOne(a => a.CourtPermission)
                    .HasForeignKey<AttendanceExitLog>(a => a.CourtPermissionId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<AttendanceExitLog>()
                .Property(x => x.Id).HasDefaultValueSql("NEWID()");

            modelBuilder.Entity<MemberFileSession>(b =>
            {
                b.Property(x => x.Id).HasDefaultValueSql("NEWID()");
                b.HasIndex(x => new { x.LegalMemberId, x.LawsuitId }).IsUnique();

                b.HasOne(x => x.LegalMember)
                    .WithMany()
                    .HasForeignKey(x => x.LegalMemberId)
                    .OnDelete(DeleteBehavior.Cascade);

                b.HasOne(x => x.Lawsuit)
                    .WithMany()
                    .HasForeignKey(x => x.LawsuitId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<NotificationUser>(b =>
            {
                b.HasKey(x => x.Id);
                b.HasIndex(x => new { x.NotificationId, x.UserId }).IsUnique();

                b.HasOne(x => x.Notification)
                    .WithMany(n => n.NotificationUsers)
                    .HasForeignKey(x => x.NotificationId)
                    .OnDelete(DeleteBehavior.Cascade);

                b.HasOne(x => x.User)
                    .WithMany()
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ============================================
            // MANY-TO-MANY (Department — Subsystem)
            // ============================================
            modelBuilder.Entity<Department>()
                .HasMany(d => d.Subsystems)
                .WithMany(s => s.Departments)
                .UsingEntity(j => j.ToTable("DepartmentSubsystems"));

            // ============================================
            // SITE SEED
            // ============================================
            modelBuilder.Seed();

            // ============================================
            // USER RELATIONS (Profile & Employee)
            // ============================================
            modelBuilder.Entity<ApplicationUser>()
                .HasOne(u => u.UserProfile)
                .WithOne(p => p.ApplicationUser)
                .HasForeignKey<UserProfile>(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ApplicationUser>()
                .HasOne(u => u.Employee)
                .WithOne(e => e.ApplicationUser)
                .HasForeignKey<Employee>(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
