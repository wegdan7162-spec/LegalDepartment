namespace LegalDepatment.Models.Entities
{
    public enum JobTitle
    {
        إداري = 1,
        مالي = 2,
        عضو_قانوني = 3,
        رئيس_قسم = 4,
        مدير = 5,
        مدير_عام = 6,
        رئيس_مجلس_الإدارة = 7,
        محامي_خاص = 8,
        مهندس_تقنية_معلومات = 9
    }

    public static class JobTitleHelper
    {
        public static string GetDisplayName(JobTitle title) => title switch
        {
            JobTitle.إداري                  => "إداري",
            JobTitle.مالي                   => "مالي",
            JobTitle.عضو_قانوني             => "عضو قانوني",
            JobTitle.رئيس_قسم               => "رئيس قسم",
            JobTitle.مدير                   => "مدير",
            JobTitle.مدير_عام               => "مدير عام",
            JobTitle.رئيس_مجلس_الإدارة     => "رئيس مجلس الإدارة",
            JobTitle.محامي_خاص             => "محامي خاص",
            JobTitle.مهندس_تقنية_معلومات   => "مهندس تقنية معلومات",
            _                               => title.ToString()
        };

        public static readonly Dictionary<int, string> All = new()
        {
            { (int)JobTitle.إداري,                 "إداري" },
            { (int)JobTitle.مالي,                  "مالي" },
            { (int)JobTitle.عضو_قانوني,            "عضو قانوني" },
            { (int)JobTitle.رئيس_قسم,              "رئيس قسم" },
            { (int)JobTitle.مدير,                  "مدير" },
            { (int)JobTitle.مدير_عام,              "مدير عام" },
            { (int)JobTitle.رئيس_مجلس_الإدارة,    "رئيس مجلس الإدارة" },
            { (int)JobTitle.محامي_خاص,            "محامي خاص" },
            { (int)JobTitle.مهندس_تقنية_معلومات,  "مهندس تقنية معلومات" }
        };
    }
}
