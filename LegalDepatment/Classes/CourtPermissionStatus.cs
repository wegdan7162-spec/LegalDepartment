namespace LegalDepatment.Classes
{
    /// <summary>حالات دورة عمل إذن المحكمة</summary>
    public static class CourtPermissionStatus
    {
        public const string Draft             = "Draft";
        public const string PendingHead       = "PendingHead";
        public const string PendingManager    = "PendingManager";
        public const string ApprovedPending   = "ApprovedPending";
        public const string Completed         = "Completed";
        public const string RejectedByHead    = "RejectedByHead";
        public const string RejectedByManager = "RejectedByManager";

        public static string GetArabic(string status) => status switch
        {
            Draft             => "مسودة",
            PendingHead       => "انتظار رئيس القسم",
            PendingManager    => "انتظار مدير الإدارة",
            ApprovedPending   => "معتمد — بانتظار التقرير",
            Completed         => "مكتمل",
            RejectedByHead    => "مرفوض من رئيس القسم",
            RejectedByManager => "مرفوض من مدير الإدارة",
            _                 => status
        };

        public static string GetBadgeClass(string status) => status switch
        {
            Draft             => "badge-cp-draft",
            PendingHead       => "badge-cp-head",
            PendingManager    => "badge-cp-manager",
            ApprovedPending   => "badge-cp-approved",
            Completed         => "badge-cp-done",
            RejectedByHead    => "badge-cp-reject",
            RejectedByManager => "badge-cp-reject",
            _                 => "badge-cp-draft"
        };

        public static string GetIcon(string status) => status switch
        {
            Draft             => "bi-pencil",
            PendingHead       => "bi-person-check",
            PendingManager    => "bi-shield-check",
            ApprovedPending   => "bi-clock-history",
            Completed         => "bi-check-circle-fill",
            RejectedByHead    => "bi-x-circle-fill",
            RejectedByManager => "bi-x-circle-fill",
            _                 => "bi-circle"
        };
    }
}
