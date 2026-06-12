namespace LegalDepatment.Models.Entities
{
    /// <summary>
    /// أسماء الوحدات (الصفحات) في النظام — تُستخدم لبناء الصلاحيات
    /// </summary>
    public static class AppModules
    {
        // ── لوحة التحكم ───────────────────────────────────────
        public const string Dashboard            = "Dashboard";

        // ── الإعدادات ─────────────────────────────────────────
        public const string Users                = "Users";
        public const string Roles                = "Roles";
        public const string UserActivity         = "UserActivity";
        public const string Trash                = "Trash";

        // ── الموارد البشرية ───────────────────────────────────
        public const string LegalMembers         = "LegalMembers";
        public const string Branches             = "Branches";
        public const string Courts               = "Courts";
        public const string Plaintiffs           = "Plaintiffs";
        public const string Defendants           = "Defendants";
        public const string Banks                = "Banks";
        public const string PrivateLawyers       = "PrivateLawyers";
        public const string LegalDivisions       = "LegalDivisions";
        public const string Departments          = "Departments";

        // ── القضايا ───────────────────────────────────────────
        public const string Lawsuits             = "Lawsuits";
        public const string SessionAttendance    = "SessionAttendance";

        // ── أذونات المحكمة ────────────────────────────────────
        public const string CourtPermissions     = "CourtPermissions";
        public const string MemberDashboard      = "MemberDashboard";

        // ── الاستشارات ────────────────────────────────────────
        public const string Consultations        = "Consultations";
        public const string LegalDecisions       = "LegalDecisions";
        public const string Contracts            = "Contracts";

        // ── السجلات ───────────────────────────────────────────
        public const string LawsuitRegistry      = "LawsuitRegistry";
        public const string AnnouncedSessions    = "AnnouncedSessions";
        public const string ExecutedJudgments    = "ExecutedJudgments";
        public const string CompanyVerdicts      = "CompanyVerdicts";

        // ── صفحات التسويات والقضايا الجديدة ──────────────────
        public const string AppealCases          = "AppealCases";
        public const string SupremeCourt         = "SupremeCourt";
        public const string ReservationsSettlement = "ReservationsSettlement";
        public const string CaseManagement       = "CaseManagement";
        public const string PrivateLawyerFees    = "PrivateLawyerFees";

        // ── الخزينة والمستندات والمراسلات ─────────────────────
        public const string Treasury             = "Treasury";
        public const string DocumentRecords      = "DocumentRecords";
        public const string MailRecords          = "MailRecords";

        // ── التقارير ──────────────────────────────────────────
        public const string Reports              = "Reports";

        /// <summary>قائمة كل الوحدات مع أسمائها العربية</summary>
        public static readonly Dictionary<string, string> AllModules = new()
        {
            // لوحة التحكم
            { Dashboard,               "لوحة التحكم" },

            // الإعدادات
            { Users,                   "المستخدمون" },
            { Roles,                   "الأدوار والصلاحيات" },
            { UserActivity,            "حركة المستخدمين" },
            { Trash,                   "سلة المحذوفات" },

            // الموارد البشرية
            { LegalMembers,            "الأعضاء القانونيين" },
            { Branches,                "الفروع" },
            { Courts,                  "المحاكم" },
            { Plaintiffs,              "المدعون" },
            { Defendants,              "المدعى عليهم" },
            { Banks,                   "المصارف" },
            { PrivateLawyers,          "المحامون الخاصون" },
            { LegalDivisions,          "الدوائر القانونية" },
            { Departments,             "الإدارات" },

            // القضايا
            { Lawsuits,                "القضايا" },
            { SessionAttendance,       "حضور الجلسات" },

            // أذونات المحكمة
            { CourtPermissions,        "أذونات المحكمة" },
            { MemberDashboard,         "لوحة تحكم العضو" },

            // الاستشارات
            { Consultations,           "الآراء" },
            { LegalDecisions,          "القرارات" },
            { Contracts,               "العقود" },

            // السجلات
            { LawsuitRegistry,         "سجل قيد الدعاوي" },
            { AnnouncedSessions,       "سجل الصحائف المعلنة" },
            { ExecutedJudgments,       "سجل الأحكام المنفذة" },
            { CompanyVerdicts,         "سجل الأحكام لصالح الشركة" },

            // التسويات والقضايا الجديدة
            { AppealCases,             "القضايا الاستئنافية" },
            { SupremeCourt,            "الطعون - المحكمة العليا" },
            { ReservationsSettlement,  "تسوية الحجوزات" },
            { CaseManagement,          "تسوية أتعاب إدارة القضايا" },
            { PrivateLawyerFees,       "تسوية أتعاب المحامين الخواص" },

            // الخزينة والمستندات والمراسلات
            { Treasury,                "الخزينة" },
            { DocumentRecords,         "سجل الوثائق القانونية" },
            { MailRecords,             "سجل الصادر والوارد" },

            // التقارير
            { Reports,                 "التقارير" },
        };
    }

    /// <summary>أنواع العمليات على كل وحدة</summary>
    public static class AppActions
    {
        public const string View   = "View";
        public const string Add    = "Add";
        public const string Edit   = "Edit";
        public const string Delete = "Delete";

        public static readonly Dictionary<string, string> All = new()
        {
            { View,   "عرض"    },
            { Add,    "إضافة"  },
            { Edit,   "تعديل"  },
            { Delete, "إلغاء/حذف" },
        };

        /// <summary>يولّد اسم الـ Claim: مثلاً "Users.View"</summary>
        public static string ClaimValue(string module, string action) => $"{module}.{action}";
    }
}
