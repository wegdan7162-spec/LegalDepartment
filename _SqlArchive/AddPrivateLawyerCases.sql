-- ================================================================
-- Migration: إضافة جدول PrivateLawyerCases
-- شغّلي هذا السكريبت مرة واحدة في SQL Server Management Studio
-- ================================================================

IF NOT EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.TABLES
    WHERE TABLE_NAME = 'PrivateLawyerCases'
)
BEGIN
    CREATE TABLE PrivateLawyerCases (
        Id              UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
        PrivateLawyerId UNIQUEIDENTIFIER NOT NULL,
        ClaimNumber     NVARCHAR(200)    NOT NULL,
        Defendant       NVARCHAR(300)    NULL,
        CourtId         UNIQUEIDENTIFIER NULL,
        ReferralDate    DATE             NOT NULL DEFAULT GETDATE(),
        CaseStatus      NVARCHAR(50)     NULL,   -- محكوم | مؤجل | مستأنف | مغلق | ملغي
        VerdictType     NVARCHAR(50)     NULL,   -- لصالح الشركة | ضد الشركة | تحت الإجراء
        JudgmentAmount  DECIMAL(18,3)    NULL,
        Notes           NVARCHAR(MAX)    NULL,
        Created         DATETIME2        NOT NULL DEFAULT GETUTCDATE(),
        Modified        DATETIME2        NULL,

        CONSTRAINT FK_PrivateLawyerCases_Lawyer
            FOREIGN KEY (PrivateLawyerId) REFERENCES PrivateLawyers(Id) ON DELETE CASCADE,

        CONSTRAINT FK_PrivateLawyerCases_Court
            FOREIGN KEY (CourtId) REFERENCES Courts(Id) ON DELETE SET NULL
    );

    PRINT 'تم إنشاء جدول PrivateLawyerCases بنجاح';
END
ELSE
    PRINT 'الجدول موجود مسبقاً';
