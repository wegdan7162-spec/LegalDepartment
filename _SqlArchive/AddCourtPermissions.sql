-- ================================================================
-- Migration: إضافة جداول إذن المحكمة
-- شغّلي هذا السكريبت مرة واحدة في SQL Server Management Studio
-- ================================================================

-- 1) إضافة أعمدة IsPersistent و RefId لجدول Notifications
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='Notifications' AND COLUMN_NAME='IsPersistent')
    ALTER TABLE Notifications ADD IsPersistent BIT NOT NULL DEFAULT 0;

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='Notifications' AND COLUMN_NAME='RefId')
    ALTER TABLE Notifications ADD RefId UNIQUEIDENTIFIER NULL;

-- 2) جدول CourtPermissions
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
        -- Head Approval
        HeadReviewerId      NVARCHAR(450)    NULL,
        HeadApprovedAt      DATETIME2        NULL,
        HeadNotes           NVARCHAR(500)    NULL,
        -- Manager Approval
        ManagerReviewerId   NVARCHAR(450)    NULL,
        ManagerApprovedAt   DATETIME2        NULL,
        ManagerNotes        NVARCHAR(500)    NULL,
        -- Attendance
        AttendanceExitLogId UNIQUEIDENTIFIER NULL,
        -- Post-Session Report
        SessionReport       NVARCHAR(MAX)    NULL,
        AttendanceConfirmed BIT              NOT NULL DEFAULT 0,
        NextSessionDate     DATETIME2        NULL,
        ReportSubmittedAt   DATETIME2        NULL,
        -- Audit
        CreatedByUserId     NVARCHAR(450)    NULL,
        Created             DATETIME2        NOT NULL DEFAULT GETUTCDATE(),
        Modified            DATETIME2        NULL,

        CONSTRAINT FK_CourtPerm_Member
            FOREIGN KEY (LegalMemberId) REFERENCES LegalMembers(Id),
        CONSTRAINT FK_CourtPerm_Court
            FOREIGN KEY (CourtId) REFERENCES Courts(Id),
        CONSTRAINT FK_CourtPerm_Lawsuit
            FOREIGN KEY (LawsuitId) REFERENCES Lawsuits(Id) ON DELETE SET NULL
    );
    PRINT 'تم إنشاء جدول CourtPermissions';
END
ELSE PRINT 'CourtPermissions موجود مسبقاً';

-- 3) جدول AttendanceExitLogs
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

        CONSTRAINT FK_AttLog_Permission
            FOREIGN KEY (CourtPermissionId) REFERENCES CourtPermissions(Id) ON DELETE CASCADE
    );
    PRINT 'تم إنشاء جدول AttendanceExitLogs';
END
ELSE PRINT 'AttendanceExitLogs موجود مسبقاً';

-- 4) جدول MemberFileSessions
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

        CONSTRAINT UQ_MemberFile UNIQUE (LegalMemberId, LawsuitId),
        CONSTRAINT FK_MFS_Member
            FOREIGN KEY (LegalMemberId) REFERENCES LegalMembers(Id) ON DELETE CASCADE,
        CONSTRAINT FK_MFS_Lawsuit
            FOREIGN KEY (LawsuitId) REFERENCES Lawsuits(Id) ON DELETE SET NULL
    );
    PRINT 'تم إنشاء جدول MemberFileSessions';
END
ELSE PRINT 'MemberFileSessions موجود مسبقاً';
