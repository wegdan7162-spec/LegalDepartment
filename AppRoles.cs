public static class AppRoles
{
    public const string SuperAdmin             = "SuperAdmin";
    public const string Admin                  = "Admin";
    public const string Programmer             = "Programmer";
    public const string ITEngineer             = "ITEngineer";
    public const string Employee               = "Employee";
    public const string DepartmentHead         = "DepartmentHead";
    public const string AdministrationManager  = "AdministrationManager";
    public const string GeneralManager         = "GeneralManager";

    public static readonly string[] All =
    {
        SuperAdmin, Admin, Programmer, ITEngineer,
        Employee, DepartmentHead, AdministrationManager, GeneralManager
    };

    public static readonly Dictionary<string, string> ArabicNames = new()
    {
        { SuperAdmin,             "سوبر ادمن"      },
        { Admin,                  "ادمن"           },
        { Programmer,             "مبرمج"          },
        { ITEngineer,             "مهندس آي تي"    },
        { Employee,               "موظف"           },
        { DepartmentHead,         "رئيس القسم"     },
        { AdministrationManager,  "مدير الإدارة"   },
        { GeneralManager,         "مدير عام"       }
    };

    public static readonly Dictionary<string, string> RoleColors = new()
    {
        { SuperAdmin,             "#7c3aed" },
        { Admin,                  "#2563eb" },
        { Programmer,             "#0891b2" },
        { ITEngineer,             "#059669" },
        { Employee,               "#6b7280" },
        { DepartmentHead,         "#d97706" },
        { AdministrationManager,  "#dc2626" },
        { GeneralManager,         "#b45309" }
    };

    public static readonly Dictionary<string, string> RoleIcons = new()
    {
        { SuperAdmin,             "bi-shield-fill-check"  },
        { Admin,                  "bi-shield-fill"        },
        { Programmer,             "bi-code-slash"         },
        { ITEngineer,             "bi-cpu-fill"           },
        { Employee,               "bi-person-fill"        },
        { DepartmentHead,         "bi-people-fill"        },
        { AdministrationManager,  "bi-building-fill"      },
        { GeneralManager,         "bi-star-fill"          }
    };
}
