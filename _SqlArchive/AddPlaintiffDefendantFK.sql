-- =============================================================
-- إضافة PlaintiffId و DefendantId كـ FK إلى السجلات الثلاثة
-- شغّلي هذا الملف في SSMS على قاعدة LegalDB1
-- =============================================================
USE LegalDB1;
GO

-- ══ AnnouncedSessions ════════════════════════════════════════
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('AnnouncedSessions') AND name='PlaintiffId')
BEGIN
    ALTER TABLE AnnouncedSessions ADD PlaintiffId UNIQUEIDENTIFIER NULL;
    ALTER TABLE AnnouncedSessions ADD CONSTRAINT FK_AS_Plaintiff
        FOREIGN KEY (PlaintiffId) REFERENCES Plaintiffs(Id) ON DELETE SET NULL;
    PRINT '✓ PlaintiffId → AnnouncedSessions';
END ELSE PRINT '← PlaintiffId في AnnouncedSessions موجود';

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('AnnouncedSessions') AND name='DefendantId')
BEGIN
    ALTER TABLE AnnouncedSessions ADD DefendantId UNIQUEIDENTIFIER NULL;
    ALTER TABLE AnnouncedSessions ADD CONSTRAINT FK_AS_Defendant
        FOREIGN KEY (DefendantId) REFERENCES Defendants(Id) ON DELETE SET NULL;
    PRINT '✓ DefendantId → AnnouncedSessions';
END ELSE PRINT '← DefendantId في AnnouncedSessions موجود';
GO

-- ══ ExecutedJudgments ════════════════════════════════════════
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('ExecutedJudgments') AND name='PlaintiffId')
BEGIN
    ALTER TABLE ExecutedJudgments ADD PlaintiffId UNIQUEIDENTIFIER NULL;
    ALTER TABLE ExecutedJudgments ADD CONSTRAINT FK_EJ_Plaintiff
        FOREIGN KEY (PlaintiffId) REFERENCES Plaintiffs(Id) ON DELETE SET NULL;
    PRINT '✓ PlaintiffId → ExecutedJudgments';
END ELSE PRINT '← PlaintiffId في ExecutedJudgments موجود';

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('ExecutedJudgments') AND name='DefendantId')
BEGIN
    ALTER TABLE ExecutedJudgments ADD DefendantId UNIQUEIDENTIFIER NULL;
    ALTER TABLE ExecutedJudgments ADD CONSTRAINT FK_EJ_Defendant
        FOREIGN KEY (DefendantId) REFERENCES Defendants(Id) ON DELETE SET NULL;
    PRINT '✓ DefendantId → ExecutedJudgments';
END ELSE PRINT '← DefendantId في ExecutedJudgments موجود';
GO

-- ══ CompanyVerdicts ═══════════════════════════════════════════
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('CompanyVerdicts') AND name='PlaintiffId')
BEGIN
    ALTER TABLE CompanyVerdicts ADD PlaintiffId UNIQUEIDENTIFIER NULL;
    ALTER TABLE CompanyVerdicts ADD CONSTRAINT FK_CV_Plaintiff
        FOREIGN KEY (PlaintiffId) REFERENCES Plaintiffs(Id) ON DELETE SET NULL;
    PRINT '✓ PlaintiffId → CompanyVerdicts';
END ELSE PRINT '← PlaintiffId في CompanyVerdicts موجود';

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('CompanyVerdicts') AND name='DefendantId')
BEGIN
    ALTER TABLE CompanyVerdicts ADD DefendantId UNIQUEIDENTIFIER NULL;
    ALTER TABLE CompanyVerdicts ADD CONSTRAINT FK_CV_Defendant
        FOREIGN KEY (DefendantId) REFERENCES Defendants(Id) ON DELETE SET NULL;
    PRINT '✓ DefendantId → CompanyVerdicts';
END ELSE PRINT '← DefendantId في CompanyVerdicts موجود';
GO

-- تسجيل Migration
IF NOT EXISTS (SELECT 1 FROM [__EFMigrationsHistory] WHERE MigrationId='20260611000004_AddPlaintiffDefendantFK')
    INSERT INTO [__EFMigrationsHistory] VALUES ('20260611000004_AddPlaintiffDefendantFK','9.0.10');
GO

PRINT '=== اكتمل التنفيذ ===';
