-- =====================================================
-- تطبيق التغييرات على قاعدة البيانات
-- شغّلي هذا الـ Script في SSMS على قاعدة LegalDB1
-- =====================================================

USE LegalDB1;
GO

-- ── 1. إضافة CourtId لجدول LegalDivisions ──────────
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('LegalDivisions') AND name = 'CourtId'
)
BEGIN
    ALTER TABLE LegalDivisions ADD CourtId uniqueidentifier NULL;

    ALTER TABLE LegalDivisions
        ADD CONSTRAINT FK_LegalDivisions_Courts_CourtId
        FOREIGN KEY (CourtId) REFERENCES Courts(Id)
        ON DELETE SET NULL;

    CREATE INDEX IX_LegalDivisions_CourtId ON LegalDivisions(CourtId);

    PRINT '✓ CourtId أضيف لجدول LegalDivisions';
END
ELSE
    PRINT '← CourtId موجود مسبقاً في LegalDivisions';
GO

-- ── 2. إضافة LegalMemberId لجدول Lawsuits ───────────
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('Lawsuits') AND name = 'LegalMemberId'
)
BEGIN
    ALTER TABLE Lawsuits ADD LegalMemberId uniqueidentifier NULL;

    ALTER TABLE Lawsuits
        ADD CONSTRAINT FK_Lawsuits_LegalMembers_LegalMemberId
        FOREIGN KEY (LegalMemberId) REFERENCES LegalMembers(Id)
        ON DELETE SET NULL;

    CREATE INDEX IX_Lawsuits_LegalMemberId ON Lawsuits(LegalMemberId);

    PRINT '✓ LegalMemberId أضيف لجدول Lawsuits';
END
ELSE
    PRINT '← LegalMemberId موجود مسبقاً في Lawsuits';
GO

-- ── 3. إضافة LegalDivisionId لجدول Lawsuits ─────────
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('Lawsuits') AND name = 'LegalDivisionId'
)
BEGIN
    ALTER TABLE Lawsuits ADD LegalDivisionId uniqueidentifier NULL;

    ALTER TABLE Lawsuits
        ADD CONSTRAINT FK_Lawsuits_LegalDivisions_LegalDivisionId
        FOREIGN KEY (LegalDivisionId) REFERENCES LegalDivisions(Id)
        ON DELETE SET NULL;

    CREATE INDEX IX_Lawsuits_LegalDivisionId ON Lawsuits(LegalDivisionId);

    PRINT '✓ LegalDivisionId أضيف لجدول Lawsuits';
END
ELSE
    PRINT '← LegalDivisionId موجود مسبقاً في Lawsuits';
GO

-- ── 4. إزالة أعمدة خاطئة إن وُجدت ──────────────────
IF EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('Lawsuits') AND name = 'SubCourtId'
)
BEGIN
    -- حذف الـ FK أولاً إن وجد
    IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Lawsuits_Courts_SubCourtId')
        ALTER TABLE Lawsuits DROP CONSTRAINT FK_Lawsuits_Courts_SubCourtId;

    IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('Lawsuits') AND name = 'IX_Lawsuits_SubCourtId')
        DROP INDEX IX_Lawsuits_SubCourtId ON Lawsuits;

    ALTER TABLE Lawsuits DROP COLUMN SubCourtId;
    PRINT '✓ SubCourtId حُذف من Lawsuits';
END
GO

IF EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('Courts') AND name = 'ParentCourtId'
)
BEGIN
    IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Courts_Courts_ParentCourtId')
        ALTER TABLE Courts DROP CONSTRAINT FK_Courts_Courts_ParentCourtId;

    IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('Courts') AND name = 'IX_Courts_ParentCourtId')
        DROP INDEX IX_Courts_ParentCourtId ON Courts;

    ALTER TABLE Courts DROP COLUMN ParentCourtId;
    PRINT '✓ ParentCourtId حُذف من Courts';
END
GO

-- ── 5. تسجيل الـ Migration في EF History ─────────────
IF NOT EXISTS (
    SELECT 1 FROM [__EFMigrationsHistory]
    WHERE MigrationId = '20260611000001_AddLegalMemberAndSubCourtToLawsuit'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] (MigrationId, ProductVersion)
    VALUES ('20260611000001_AddLegalMemberAndSubCourtToLawsuit', '9.0.10');
    PRINT '✓ Migration سُجّل في EF History';
END
GO

PRINT '';
PRINT '=== اكتملت جميع التغييرات بنجاح ===';
