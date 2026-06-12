namespace LegalDepatment.Classes
{
    public static class AppRoles
    {
        // ── أسماء الأدوار (تطابق قاعدة البيانات) ─────────────────────────────
        public const string SuperAdmin            = "SuperAdmin";
        public const string Admin                 = "Admin";
        public const string Programmer            = "Programmer";
        public const string ITEngineer            = "ITEngineer";
        public const string Employee              = "Employee";
        public const string DepartmentHead        = "DepartmentHead";
        public const string AdministrationManager = "AdministrationManager";
        public const string GeneralManager        = "GeneralManager";

        // دور المبرمج القديم (للتوافق مع الكود الحالي)
        public const string Prog                  = "Prog";

        public static readonly string[] All =
        {
            SuperAdmin, Admin, Programmer, ITEngineer,
            Employee, DepartmentHead, AdministrationManager, GeneralManager
        };

        // ── الأسماء العربية ──────────────────────────────────────────────────
        public static readonly Dictionary<string, string> ArabicNames = new()
        {
            { SuperAdmin,             "سوبر ادمن"       },
            { Admin,                  "ادمن"            },
            { Programmer,             "مبرمج"           },
            { ITEngineer,             "مهندس آي تي"     },
            { Employee,               "موظف"            },
            { DepartmentHead,         "رئيس القسم"      },
            { AdministrationManager,  "مدير الإدارة"    },
            { GeneralManager,         "مدير عام"        },
            { Prog,                   "مبرمج النظام"    },
        };

        // ── الألوان ───────────────────────────────────────────────────────────
        public static readonly Dictionary<string, string> Colors = new()
        {
            { SuperAdmin,             "#7c3aed" },
            { Admin,                  "#2563eb" },
            { Programmer,             "#0891b2" },
            { ITEngineer,             "#059669" },
            { Employee,               "#6b7280" },
            { DepartmentHead,         "#d97706" },
            { AdministrationManager,  "#dc2626" },
            { GeneralManager,         "#b45309" },
            { Prog,                   "#7c3aed" },
        };

        // ── الأيقونات ─────────────────────────────────────────────────────────
        public static readonly Dictionary<string, string> Icons = new()
        {
            { SuperAdmin,             "bi-shield-fill-check" },
            { Admin,                  "bi-shield-fill"       },
            { Programmer,             "bi-code-slash"        },
            { ITEngineer,             "bi-cpu-fill"          },
            { Employee,               "bi-person-fill"       },
            { DepartmentHead,         "bi-people-fill"       },
            { AdministrationManager,  "bi-building-fill"     },
            { GeneralManager,         "bi-star-fill"         },
            { Prog,                   "bi-shield-fill-check" },
        };

        // ── دوال مساعدة ───────────────────────────────────────────────────────
        public static string GetArabic(string role) =>
            ArabicNames.TryGetValue(role, out var ar) ? ar : role;

        public static string GetColor(string role) =>
            Colors.TryGetValue(role, out var c) ? c : "#6b7280";

        public static string GetIcon(string role) =>
            Icons.TryGetValue(role, out var i) ? i : "bi-person";
    }
}
