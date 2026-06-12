using LegalDepatment.Models;
using LegalDepatment.Models.Entities;

namespace LegalDepatment.Classes
{
    /// <summary>
    /// مساعد تسجيل العمليات في سلة المحذوفات
    /// استدعِه قبل أي Remove() مباشرة
    /// </summary>
    public static class TrashHelper
    {
        public static void Log(
            ApplicationDbContext db,
            string entityType,
            string entityName,
            string? deletedBy,
            string? reason = null)
        {
            db.DeletedRecords.Add(new DeletedRecord
            {
                Id         = Guid.NewGuid(),
                EntityType = entityType,
                EntityName = entityName,
                DeletedBy  = deletedBy,
                DeletedAt  = DateTime.UtcNow,
                Reason     = reason,
                Created    = DateTime.UtcNow
            });
        }
    }

    /// <summary>أسماء الأنواع المعتمدة في سلة المحذوفات</summary>
    public static class TrashTypes
    {
        // السجلات الرسمية
        public const string AnnouncedSession    = "سجل الصحائف المعلنة";
        public const string ExecutedJudgment    = "سجل الأحكام المنفذة";
        public const string CompanyVerdict      = "سجل أحكام الشركة";
        public const string Lawsuit             = "القضايا";
        public const string MailRecord          = "سجل المراسلات";
        public const string DocumentRecord      = "سجل المستندات";

        // القضايا والتسويات
        public const string AppealCase          = "القضايا الاستئنافية";
        public const string SupremeCourt        = "الطعون - المحكمة العليا";
        public const string ReservationSettlement = "تسوية الحجوزات";
        public const string CaseManagement      = "تسوية أتعاب إدارة القضايا";

        // الموارد البشرية
        public const string LegalMember         = "الأعضاء القانونيون";
        public const string PrivateLawyer       = "المحامون الخاصون";
        public const string PrivateLawyerFee    = "تسوية أتعاب المحامين الخواص";
        public const string Lawyer              = "المحامون";
        public const string StaffRole           = "الصفات الوظيفية";

        // البيانات الأساسية
        public const string Bank                = "المصارف";
        public const string Branch              = "الفروع";
        public const string Court               = "المحاكم";
        public const string Plaintiff           = "المدعون";
        public const string Defendant           = "المدعى عليهم";
        public const string Department          = "الإدارات";
        public const string LegalDivision       = "الدوائر القانونية";
        public const string ConcernedEntity     = "الجهات المعنية";

        // الاستشارات
        public const string Consultation        = "الاستشارات";
        public const string LegalDecision       = "القرارات";
        public const string Contract            = "العقود";
        public const string LegalOpinion        = "الآراء القانونية";

        // أذونات المحكمة
        public const string CourtPermission     = "أذونات المحكمة";

        // المكتبة والمرفقات
        public const string LibraryItem         = "المكتبة القانونية";
        public const string Attachment          = "المرفقات";

        // الخزينة
        public const string Treasury            = "الخزينة";

        // المستخدمون
        public const string User                = "المستخدمون";

        // ── مجموعات للعرض في صفحة الترا ──────────────────────
        public static readonly Dictionary<string, string[]> Groups = new()
        {
            ["السجلات الرسمية"] = new[]
            {
                AnnouncedSession, ExecutedJudgment, CompanyVerdict,
                Lawsuit, MailRecord, DocumentRecord
            },
            ["القضايا والتسويات"] = new[]
            {
                AppealCase, SupremeCourt, ReservationSettlement, CaseManagement
            },
            ["الموارد البشرية"] = new[]
            {
                LegalMember, PrivateLawyer, PrivateLawyerFee, Lawyer, StaffRole
            },
            ["البيانات الأساسية"] = new[]
            {
                Bank, Branch, Court, Plaintiff, Defendant,
                Department, LegalDivision, ConcernedEntity
            },
            ["الاستشارات"] = new[] { Consultation, LegalDecision, Contract, LegalOpinion },
            ["أذونات المحكمة"] = new[] { CourtPermission },
            ["المكتبة والمرفقات"] = new[] { LibraryItem, Attachment },
            ["الخزينة"]    = new[] { Treasury },
            ["المستخدمون"] = new[] { User },
        };
    }
}
