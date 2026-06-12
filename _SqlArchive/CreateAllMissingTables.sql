-- =============================================================
-- إنشاء كل الجداول الناقصة + الأعمدة الجديدة
-- شغّلي هذا الملف في SSMS على قاعدة LegalDB1
-- =============================================================
USE LegalDB1;
GO

-- ══════════════════════════════════════════════════════════════
-- 1. AnnouncedSessions — سجل الصحائف المعلنة
-- ══════════════════════════════════════════════════════════════
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME='AnnouncedSessions')
BEGIN
    CREATE TABLE AnnouncedSessions (
        Id                   UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
        IncidentNumber       NVARCHAR(200)    NOT NULL,
        BranchId             UNIQUEIDENTIFIER NULL,
        PlaintiffName        NVARCHAR(300)    NOT NULL,
        DefendantName        NVARCHAR(300)    NULL,
        CourtId              UNIQUEIDENTIFIER NULL,
        LegalMemberId        UNIQUEIDENTIFIER NULL,
        PrimaryLawsuitNumber NVARCHAR(100)    NULL,
        AppealNumber         NVARCHAR(100)    NULL,
        CassationNumber      NVARCHAR(100)    NULL,
        AnnouncementDate     DATETIME2        NOT NULL DEFAULT GETDATE(),
        RegistrationDate     DATETIME2        NOT NULL DEFAULT GETDATE(),
        SessionType          NVARCHAR(200)    NULL,
        JudgmentAmount       DECIMAL(18,3)    NULL,
        ActionTaken          NVARCHAR(500)    NULL,
        Notes                NVARCHAR(MAX)    NULL,
        Created              DATETIME2        NOT NULL DEFAULT GETUTCDATE(),
        Modified             DATETIME2        NULL,
        CONSTRAINT FK_AS_Branch  FOREIGN KEY (BranchId)      REFERENCES Branches(Id)     ON DELETE SET NULL,
        CONSTRAINT FK_AS_Court   FOREIGN KEY (CourtId)       REFERENCES Courts(Id)       ON DELETE SET NULL,
        CONSTRAINT FK_AS_Member  FOREIGN KEY (LegalMemberId) REFERENCES LegalMembers(Id) ON DELETE SET NULL
    );
    PRINT '✓ AnnouncedSessions';
END ELSE PRINT '← AnnouncedSessions موجودة';
GO

-- ══════════════════════════════════════════════════════════════
-- 2. ExecutedJudgments — سجل الأحكام المنفّذة
-- ══════════════════════════════════════════════════════════════
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME='ExecutedJudgments')
BEGIN
    CREATE TABLE ExecutedJudgments (
        Id                   UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
        IncidentNumber       NVARCHAR(200)    NOT NULL,
        BranchId             UNIQUEIDENTIFIER NULL,
        PlaintiffName        NVARCHAR(300)    NOT NULL,
        DefendantName        NVARCHAR(300)    NULL,
        CourtId              UNIQUEIDENTIFIER NULL,
        LegalMemberId        UNIQUEIDENTIFIER NULL,
        RegistrationDate     DATETIME2        NOT NULL DEFAULT GETDATE(),
        PrimaryLawsuitNumber NVARCHAR(100)    NULL,
        AppealNumber         NVARCHAR(100)    NULL,
        ActionTaken          NVARCHAR(500)    NULL,
        JudgmentText         NVARCHAR(500)    NULL,
        JudgmentAmount       DECIMAL(18,3)    NULL,
        Notes                NVARCHAR(MAX)    NULL,
        Created              DATETIME2        NOT NULL DEFAULT GETUTCDATE(),
        Modified             DATETIME2        NULL,
        CONSTRAINT FK_EJ_Branch  FOREIGN KEY (BranchId)      REFERENCES Branches(Id)     ON DELETE SET NULL,
        CONSTRAINT FK_EJ_Court   FOREIGN KEY (CourtId)       REFERENCES Courts(Id)       ON DELETE SET NULL,
        CONSTRAINT FK_EJ_Member  FOREIGN KEY (LegalMemberId) REFERENCES LegalMembers(Id) ON DELETE SET NULL
    );
    PRINT '✓ ExecutedJudgments';
END ELSE PRINT '← ExecutedJudgments موجودة';
GO

-- ══════════════════════════════════════════════════════════════
-- 3. CompanyVerdicts — سجل الأحكام لصالح وضد الشركة
-- ══════════════════════════════════════════════════════════════
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME='CompanyVerdicts')
BEGIN
    CREATE TABLE CompanyVerdicts (
        Id                   UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
        IncidentNumber       NVARCHAR(200)    NOT NULL,
        BranchId             UNIQUEIDENTIFIER NULL,
        PlaintiffName        NVARCHAR(300)    NOT NULL,
        DefendantName        NVARCHAR(300)    NULL,
        CourtId              UNIQUEIDENTIFIER NULL,
        LegalMemberId        UNIQUEIDENTIFIER NULL,
        RegistrationDate     DATETIME2        NOT NULL DEFAULT GETDATE(),
        PrimaryLawsuitNumber NVARCHAR(100)    NULL,
        AppealNumber         NVARCHAR(100)    NULL,
        ActionTaken          NVARCHAR(500)    NULL,
        JudgmentText         NVARCHAR(500)    NULL,
        JudgmentAmount       DECIMAL(18,3)    NULL,
        VerdictType          NVARCHAR(50)     NOT NULL DEFAULT N'لصالح الشركة',
        Notes                NVARCHAR(MAX)    NULL,
        Created              DATETIME2        NOT NULL DEFAULT GETUTCDATE(),
        Modified             DATETIME2        NULL,
        CONSTRAINT FK_CV_Branch  FOREIGN KEY (BranchId)      REFERENCES Branches(Id)     ON DELETE SET NULL,
        CONSTRAINT FK_CV_Court   FOREIGN KEY (CourtId)       REFERENCES Courts(Id)       ON DELETE SET NULL,
        CONSTRAINT FK_CV_Member  FOREIGN KEY (LegalMemberId) REFERENCES LegalMembers(Id) ON DELETE SET NULL
    );
    PRINT '✓ CompanyVerdicts';
END ELSE PRINT '← CompanyVerdicts موجودة';
GO

-- ══════════════════════════════════════════════════════════════
-- 4. AppealCases — قضايا الاستئناف
-- ══════════════════════════════════════════════════════════════
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME='AppealCases')
BEGIN
    CREATE TABLE AppealCases (
        Id                   UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
        IncidentNumber       NVARCHAR(200)    NOT NULL,
        AppealCaseNumber     NVARCHAR(100)    NULL,
        RegistrationDate     DATETIME2        NOT NULL DEFAULT GETDATE(),
        BranchId             UNIQUEIDENTIFIER NULL,
        CourtId              UNIQUEIDENTIFIER NULL,
        LegalMemberId        UNIQUEIDENTIFIER NULL,
        PlaintiffName        NVARCHAR(300)    NOT NULL,
        DefendantName        NVARCHAR(300)    NULL,
        PrimaryLawsuitNumber NVARCHAR(100)    NULL,
        CaseType             NVARCHAR(100)    NULL,
        ClaimAmount          DECIMAL(18,3)    NULL,
        JudgmentAmount       DECIMAL(18,3)    NULL,
        NextHearingDate      DATETIME2        NULL,
        LastHearingResult    NVARCHAR(500)    NULL,
        Status               NVARCHAR(50)     NOT NULL DEFAULT N'نشطة',
        Notes                NVARCHAR(MAX)    NULL,
        Created              DATETIME2        NOT NULL DEFAULT GETUTCDATE(),
        Modified             DATETIME2        NULL,
        CONSTRAINT FK_AC_Branch  FOREIGN KEY (BranchId)      REFERENCES Branches(Id)     ON DELETE SET NULL,
        CONSTRAINT FK_AC_Court   FOREIGN KEY (CourtId)       REFERENCES Courts(Id)       ON DELETE SET NULL,
        CONSTRAINT FK_AC_Member  FOREIGN KEY (LegalMemberId) REFERENCES LegalMembers(Id) ON DELETE SET NULL
    );
    PRINT '✓ AppealCases';
END ELSE PRINT '← AppealCases موجودة';
GO

-- ══════════════════════════════════════════════════════════════
-- 5. SupremeCourtCases — قضايا المحكمة العليا
-- ══════════════════════════════════════════════════════════════
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME='SupremeCourtCases')
BEGIN
    CREATE TABLE SupremeCourtCases (
        Id                   UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
        IncidentNumber       NVARCHAR(200)    NOT NULL,
        CassationNumber      NVARCHAR(100)    NULL,
        AppealCaseNumber     NVARCHAR(100)    NULL,
        RegistrationDate     DATETIME2        NOT NULL DEFAULT GETDATE(),
        BranchId             UNIQUEIDENTIFIER NULL,
        CourtId              UNIQUEIDENTIFIER NULL,
        LegalMemberId        UNIQUEIDENTIFIER NULL,
        PlaintiffName        NVARCHAR(300)    NOT NULL,
        DefendantName        NVARCHAR(300)    NULL,
        PrimaryLawsuitNumber NVARCHAR(100)    NULL,
        CaseType             NVARCHAR(100)    NULL,
        ClaimAmount          DECIMAL(18,3)    NULL,
        JudgmentAmount       DECIMAL(18,3)    NULL,
        NextHearingDate      DATETIME2        NULL,
        LastHearingResult    NVARCHAR(500)    NULL,
        Status               NVARCHAR(50)     NOT NULL DEFAULT N'نشطة',
        Notes                NVARCHAR(MAX)    NULL,
        Created              DATETIME2        NOT NULL DEFAULT GETUTCDATE(),
        Modified             DATETIME2        NULL,
        CONSTRAINT FK_SC_Branch  FOREIGN KEY (BranchId)      REFERENCES Branches(Id)     ON DELETE SET NULL,
        CONSTRAINT FK_SC_Court   FOREIGN KEY (CourtId)       REFERENCES Courts(Id)       ON DELETE SET NULL,
        CONSTRAINT FK_SC_Member  FOREIGN KEY (LegalMemberId) REFERENCES LegalMembers(Id) ON DELETE SET NULL
    );
    PRINT '✓ SupremeCourtCases';
END ELSE PRINT '← SupremeCourtCases موجودة';
GO

-- ══════════════════════════════════════════════════════════════
-- 6. ReservationSettlements — التحفظات والتسويات
-- ══════════════════════════════════════════════════════════════
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME='ReservationSettlements')
BEGIN
    CREATE TABLE ReservationSettlements (
        Id                UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
        IncidentNumber    NVARCHAR(200)    NOT NULL,
        ReserveeName      NVARCHAR(300)    NOT NULL,
        ReservationSource NVARCHAR(200)    NULL,
        ReservationDate   DATETIME2        NOT NULL DEFAULT GETDATE(),
        SettlementDate    DATETIME2        NULL,
        BranchId          UNIQUEIDENTIFIER NULL,
        LegalMemberId     UNIQUEIDENTIFIER NULL,
        ReservationAmount DECIMAL(18,3)    NULL,
        SettledAmount     DECIMAL(18,3)    NULL,
        Status            NVARCHAR(50)     NOT NULL DEFAULT N'قيد المعالجة',
        CourtOrderNumber  NVARCHAR(100)    NULL,
        Notes             NVARCHAR(MAX)    NULL,
        Created           DATETIME2        NOT NULL DEFAULT GETUTCDATE(),
        Modified          DATETIME2        NULL,
        CONSTRAINT FK_RS_Branch  FOREIGN KEY (BranchId)      REFERENCES Branches(Id)     ON DELETE SET NULL,
        CONSTRAINT FK_RS_Member  FOREIGN KEY (LegalMemberId) REFERENCES LegalMembers(Id) ON DELETE SET NULL
    );
    PRINT '✓ ReservationSettlements';
END ELSE PRINT '← ReservationSettlements موجودة';
GO

-- ══════════════════════════════════════════════════════════════
-- 7. CaseManagementFees — أتعاب إدارة القضايا
-- ══════════════════════════════════════════════════════════════
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME='CaseManagementFees')
BEGIN
    CREATE TABLE CaseManagementFees (
        Id                     UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
        IncidentNumber         NVARCHAR(200)    NOT NULL,
        SettlementCommittee    NVARCHAR(300)    NULL,
        CaseStage              NVARCHAR(200)    NULL,
        PlaintiffName          NVARCHAR(300)    NOT NULL,
        BranchId               UNIQUEIDENTIFIER NULL,
        Division               NVARCHAR(200)    NULL,
        LegalMemberId          UNIQUEIDENTIFIER NULL,
        CaseManagementFileNumber NVARCHAR(100)  NULL,
        PrimaryLawsuitNumber   NVARCHAR(100)    NULL,
        AppealNumber           NVARCHAR(100)    NULL,
        CassationNumber        NVARCHAR(100)    NULL,
        LetterDate             DATETIME2        NULL,
        RegistrationDate       DATETIME2        NOT NULL DEFAULT GETDATE(),
        ExecutionStatus        NVARCHAR(200)    NULL,
        AppealFees             DECIMAL(18,3)    NULL,
        SupremeFees            DECIMAL(18,3)    NULL,
        Notes                  NVARCHAR(MAX)    NULL,
        Created                DATETIME2        NOT NULL DEFAULT GETUTCDATE(),
        Modified               DATETIME2        NULL,
        CONSTRAINT FK_CMF_Branch  FOREIGN KEY (BranchId)      REFERENCES Branches(Id)     ON DELETE SET NULL,
        CONSTRAINT FK_CMF_Member  FOREIGN KEY (LegalMemberId) REFERENCES LegalMembers(Id) ON DELETE SET NULL
    );
    PRINT '✓ CaseManagementFees';
END ELSE PRINT '← CaseManagementFees موجودة';
GO

-- ══════════════════════════════════════════════════════════════
-- 8. PrivateLawyerFees — أتعاب المحامين الخاصين
-- ══════════════════════════════════════════════════════════════
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME='PrivateLawyerFees')
BEGIN
    CREATE TABLE PrivateLawyerFees (
        Id              UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
        IncidentNumber  NVARCHAR(200)    NOT NULL,
        FileNumber      NVARCHAR(100)    NULL,
        PrivateLawyerId UNIQUEIDENTIFIER NULL,
        BranchId        UNIQUEIDENTIFIER NULL,
        CourtId         UNIQUEIDENTIFIER NULL,
        LegalMemberId   UNIQUEIDENTIFIER NULL,
        ContractNumber  NVARCHAR(100)    NULL,
        FileStatus      NVARCHAR(50)     NULL,
        VerdictType     NVARCHAR(50)     NULL,
        JudgmentAmount  DECIMAL(18,3)    NULL,
        FeeDate         DATETIME2        NOT NULL DEFAULT GETDATE(),
        PaymentDate     DATETIME2        NULL,
        TotalFees       DECIMAL(18,3)    NOT NULL DEFAULT 0,
        PaidAmount      DECIMAL(18,3)    NOT NULL DEFAULT 0,
        PaymentStatus   NVARCHAR(50)     NOT NULL DEFAULT N'غير مسدد',
        PaymentMethod   NVARCHAR(100)    NULL,
        Notes           NVARCHAR(MAX)    NULL,
        Created         DATETIME2        NOT NULL DEFAULT GETUTCDATE(),
        Modified        DATETIME2        NULL,
        CONSTRAINT FK_PLF_Lawyer FOREIGN KEY (PrivateLawyerId) REFERENCES PrivateLawyers(Id) ON DELETE SET NULL,
        CONSTRAINT FK_PLF_Branch FOREIGN KEY (BranchId)        REFERENCES Branches(Id)       ON DELETE SET NULL,
        CONSTRAINT FK_PLF_Court  FOREIGN KEY (CourtId)         REFERENCES Courts(Id)         ON DELETE SET NULL,
        CONSTRAINT FK_PLF_Member FOREIGN KEY (LegalMemberId)   REFERENCES LegalMembers(Id)   ON DELETE SET NULL
    );
    PRINT '✓ PrivateLawyerFees';
END ELSE PRINT '← PrivateLawyerFees موجودة';
GO

-- ══════════════════════════════════════════════════════════════
-- 9. LegalOpinions — الآراء القانونية
-- ══════════════════════════════════════════════════════════════
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME='LegalOpinions')
BEGIN
    CREATE TABLE LegalOpinions (
        Id             UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
        OpinionNumber  NVARCHAR(100)    NOT NULL,
        Subject        NVARCHAR(500)    NOT NULL,
        RequestingParty NVARCHAR(300)   NULL,
        RequestDate    DATETIME2        NOT NULL DEFAULT GETUTCDATE(),
        OpinionDate    DATETIME2        NULL,
        PreparedBy     NVARCHAR(200)    NULL,
        Content        NVARCHAR(MAX)    NULL,
        Status         NVARCHAR(50)     NOT NULL DEFAULT N'جديد',
        Created        DATETIME2        NOT NULL DEFAULT GETUTCDATE(),
        Modified       DATETIME2        NULL
    );
    PRINT '✓ LegalOpinions';
END ELSE PRINT '← LegalOpinions موجودة';
GO

-- ══════════════════════════════════════════════════════════════
-- 10. LegalDecisions — القرارات القانونية
-- ══════════════════════════════════════════════════════════════
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME='LegalDecisions')
BEGIN
    CREATE TABLE LegalDecisions (
        Id             UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
        DecisionNumber NVARCHAR(100)    NOT NULL,
        Title          NVARCHAR(500)    NOT NULL,
        DecisionDate   DATETIME2        NOT NULL DEFAULT GETUTCDATE(),
        IssuedBy       NVARCHAR(200)    NULL,
        Content        NVARCHAR(MAX)    NULL,
        Status         NVARCHAR(50)     NOT NULL DEFAULT N'نافذ',
        Created        DATETIME2        NOT NULL DEFAULT GETUTCDATE(),
        Modified       DATETIME2        NULL
    );
    PRINT '✓ LegalDecisions';
END ELSE PRINT '← LegalDecisions موجودة';
GO

-- ══════════════════════════════════════════════════════════════
-- 11. Contracts — العقود
-- ══════════════════════════════════════════════════════════════
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME='Contracts')
BEGIN
    CREATE TABLE Contracts (
        Id             UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
        ContractNumber NVARCHAR(100)    NOT NULL,
        Title          NVARCHAR(500)    NOT NULL,
        ContractDate   DATETIME2        NOT NULL DEFAULT GETUTCDATE(),
        ExpiryDate     DATETIME2        NULL,
        PartyA         NVARCHAR(300)    NULL,
        PartyB         NVARCHAR(300)    NULL,
        Value          DECIMAL(18,3)    NULL,
        Status         NVARCHAR(50)     NOT NULL DEFAULT N'ساري',
        Notes          NVARCHAR(MAX)    NULL,
        Created        DATETIME2        NOT NULL DEFAULT GETUTCDATE(),
        Modified       DATETIME2        NULL
    );
    PRINT '✓ Contracts';
END ELSE PRINT '← Contracts موجودة';
GO

-- ══════════════════════════════════════════════════════════════
-- 12. DeletedRecords — سلة المحذوفات
-- ══════════════════════════════════════════════════════════════
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME='DeletedRecords')
BEGIN
    CREATE TABLE DeletedRecords (
        Id         UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
        EntityType NVARCHAR(100)    NOT NULL,
        EntityName NVARCHAR(500)    NOT NULL,
        DeletedBy  NVARCHAR(300)    NULL,
        DeletedAt  DATETIME2        NOT NULL DEFAULT GETUTCDATE(),
        Reason     NVARCHAR(MAX)    NULL,
        Created    DATETIME2        NOT NULL DEFAULT GETUTCDATE(),
        Modified   DATETIME2        NULL
    );
    PRINT '✓ DeletedRecords';
END ELSE PRINT '← DeletedRecords موجودة';
GO

-- ══════════════════════════════════════════════════════════════
-- 13. CourtPermissions + AttendanceExitLogs + MemberFileSessions
--     (إن لم تكن شُغّلت AddCourtPermissions.sql مسبقاً)
-- ══════════════════════════════════════════════════════════════
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME='CourtPermissions')
BEGIN
    CREATE TABLE CourtPermissions (
        Id                  UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
        RequestNumber       NVARCHAR(30)     NOT NULL,
        LegalMemberId       UNIQUEIDENTIFIER NOT NULL,
        LawsuitId           UNIQUEIDENTIFIER NULL,
        CourtId             UNIQUEIDENTIFIER NOT NULL,
        DivisionName        NVARCHAR(200)    NOT NULL,
        SessionDate         DATETIME2        NOT NULL,
        Status              NVARCHAR(50)     NOT NULL DEFAULT 'Draft',
        HeadReviewerId      NVARCHAR(450)    NULL,
        HeadApprovedAt      DATETIME2        NULL,
        HeadNotes           NVARCHAR(500)    NULL,
        ManagerReviewerId   NVARCHAR(450)    NULL,
        ManagerApprovedAt   DATETIME2        NULL,
        ManagerNotes        NVARCHAR(500)    NULL,
        AttendanceExitLogId UNIQUEIDENTIFIER NULL,
        SessionReport       NVARCHAR(MAX)    NULL,
        AttendanceConfirmed BIT              NOT NULL DEFAULT 0,
        NextSessionDate     DATETIME2        NULL,
        ReportSubmittedAt   DATETIME2        NULL,
        CreatedByUserId     NVARCHAR(450)    NULL,
        Created             DATETIME2        NOT NULL DEFAULT GETUTCDATE(),
        Modified            DATETIME2        NULL,
        CONSTRAINT FK_CP_Member  FOREIGN KEY (LegalMemberId) REFERENCES LegalMembers(Id),
        CONSTRAINT FK_CP_Court   FOREIGN KEY (CourtId)       REFERENCES Courts(Id),
        CONSTRAINT FK_CP_Lawsuit FOREIGN KEY (LawsuitId)     REFERENCES Lawsuits(Id) ON DELETE SET NULL
    );
    PRINT '✓ CourtPermissions';
END ELSE PRINT '← CourtPermissions موجودة';
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME='AttendanceExitLogs')
BEGIN
    CREATE TABLE AttendanceExitLogs (
        Id                UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
        CourtPermissionId UNIQUEIDENTIFIER NOT NULL,
        LegalMemberId     UNIQUEIDENTIFIER NOT NULL,
        ExitTime          DATETIME2        NOT NULL DEFAULT GETDATE(),
        ReturnTime        DATETIME2        NULL,
        Source            NVARCHAR(50)     NOT NULL DEFAULT 'CourtPermission',
        Created           DATETIME2        NOT NULL DEFAULT GETUTCDATE(),
        Modified          DATETIME2        NULL,
        CONSTRAINT FK_AEL_Perm FOREIGN KEY (CourtPermissionId) REFERENCES CourtPermissions(Id) ON DELETE CASCADE
    );
    PRINT '✓ AttendanceExitLogs';
END ELSE PRINT '← AttendanceExitLogs موجودة';
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME='MemberFileSessions')
BEGIN
    CREATE TABLE MemberFileSessions (
        Id            UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
        LegalMemberId UNIQUEIDENTIFIER NOT NULL,
        LawsuitId     UNIQUEIDENTIFIER NULL,
        SessionCount  INT              NOT NULL DEFAULT 0,
        LastSession   DATETIME2        NULL,
        Created       DATETIME2        NOT NULL DEFAULT GETUTCDATE(),
        Modified      DATETIME2        NULL,
        CONSTRAINT FK_MFS_Member  FOREIGN KEY (LegalMemberId) REFERENCES LegalMembers(Id) ON DELETE CASCADE,
        CONSTRAINT FK_MFS_Lawsuit FOREIGN KEY (LawsuitId)     REFERENCES Lawsuits(Id)    ON DELETE SET NULL
    );
    PRINT '✓ MemberFileSessions';
END ELSE PRINT '← MemberFileSessions موجودة';
GO

-- ══════════════════════════════════════════════════════════════
-- 14. PrivateLawyerCases (إن لم تكن شُغّلت AddPrivateLawyerCases.sql)
-- ══════════════════════════════════════════════════════════════
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME='PrivateLawyerCases')
BEGIN
    CREATE TABLE PrivateLawyerCases (
        Id              UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
        PrivateLawyerId UNIQUEIDENTIFIER NOT NULL,
        ClaimNumber     NVARCHAR(200)    NOT NULL,
        Defendant       NVARCHAR(300)    NULL,
        CourtId         UNIQUEIDENTIFIER NULL,
        ReferralDate    DATETIME2        NOT NULL DEFAULT GETDATE(),
        CaseStatus      NVARCHAR(50)     NULL,
        VerdictType     NVARCHAR(50)     NULL,
        JudgmentAmount  DECIMAL(18,3)    NULL,
        Notes           NVARCHAR(MAX)    NULL,
        Created         DATETIME2        NOT NULL DEFAULT GETUTCDATE(),
        Modified        DATETIME2        NULL,
        CONSTRAINT FK_PLC_Lawyer FOREIGN KEY (PrivateLawyerId) REFERENCES PrivateLawyers(Id) ON DELETE CASCADE,
        CONSTRAINT FK_PLC_Court  FOREIGN KEY (CourtId)         REFERENCES Courts(Id)         ON DELETE SET NULL
    );
    PRINT '✓ PrivateLawyerCases';
END ELSE PRINT '← PrivateLawyerCases موجودة';
GO

-- ══════════════════════════════════════════════════════════════
-- 15. أعمدة جديدة على الجداول الموجودة
-- ══════════════════════════════════════════════════════════════

-- LegalMemberId في Lawsuits
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Lawsuits') AND name='LegalMemberId')
BEGIN
    ALTER TABLE Lawsuits ADD LegalMemberId UNIQUEIDENTIFIER NULL;
    ALTER TABLE Lawsuits ADD CONSTRAINT FK_L_Member FOREIGN KEY (LegalMemberId) REFERENCES LegalMembers(Id) ON DELETE SET NULL;
    PRINT '✓ LegalMemberId → Lawsuits';
END ELSE PRINT '← LegalMemberId في Lawsuits موجود';

-- LegalDivisionId في Lawsuits
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Lawsuits') AND name='LegalDivisionId')
BEGIN
    ALTER TABLE Lawsuits ADD LegalDivisionId UNIQUEIDENTIFIER NULL;
    ALTER TABLE Lawsuits ADD CONSTRAINT FK_L_Division FOREIGN KEY (LegalDivisionId) REFERENCES LegalDivisions(Id) ON DELETE SET NULL;
    PRINT '✓ LegalDivisionId → Lawsuits';
END ELSE PRINT '← LegalDivisionId في Lawsuits موجود';

-- CourtId في LegalDivisions
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('LegalDivisions') AND name='CourtId')
BEGIN
    ALTER TABLE LegalDivisions ADD CourtId UNIQUEIDENTIFIER NULL;
    ALTER TABLE LegalDivisions ADD CONSTRAINT FK_LD_Court FOREIGN KEY (CourtId) REFERENCES Courts(Id) ON DELETE SET NULL;
    PRINT '✓ CourtId → LegalDivisions';
END ELSE PRINT '← CourtId في LegalDivisions موجود';

-- IsPersistent و RefId في Notifications
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Notifications') AND name='IsPersistent')
BEGIN
    ALTER TABLE Notifications ADD IsPersistent BIT NOT NULL DEFAULT 0;
    PRINT '✓ IsPersistent → Notifications';
END
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Notifications') AND name='RefId')
BEGIN
    ALTER TABLE Notifications ADD RefId UNIQUEIDENTIFIER NULL;
    PRINT '✓ RefId → Notifications';
END
GO

-- ══════════════════════════════════════════════════════════════
-- 16. تسجيل Migration في EF History
-- ══════════════════════════════════════════════════════════════
IF NOT EXISTS (SELECT 1 FROM [__EFMigrationsHistory] WHERE MigrationId='20260611000001_AddLegalMemberAndSubCourtToLawsuit')
    INSERT INTO [__EFMigrationsHistory] VALUES ('20260611000001_AddLegalMemberAndSubCourtToLawsuit','9.0.10');

IF NOT EXISTS (SELECT 1 FROM [__EFMigrationsHistory] WHERE MigrationId='20260611000002_CreateAllMissingTables')
    INSERT INTO [__EFMigrationsHistory] VALUES ('20260611000002_CreateAllMissingTables','9.0.10');
GO

PRINT '';
PRINT '=== اكتمل تنفيذ السكريبت بنجاح ===';
