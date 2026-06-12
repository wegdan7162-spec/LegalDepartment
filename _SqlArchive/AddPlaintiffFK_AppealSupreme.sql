-- =============================================================
-- إضافة PlaintiffId و DefendantId إلى AppealCases و SupremeCourtCases
-- شغّلي هذا الملف في SSMS على قاعدة LegalDB1
-- =============================================================
USE LegalDB1;
GO

-- ══ AppealCases ════════════════════════════════════════════════
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('AppealCases') AND name='PlaintiffId')
BEGIN
    ALTER TABLE AppealCases ADD PlaintiffId UNIQUEIDENTIFIER NULL;
    ALTER TABLE AppealCases ADD CONSTRAINT FK_AC_Plaintiff
        FOREIGN KEY (PlaintiffId) REFERENCES Plaintiffs(Id) ON DELETE SET NULL;
    PRINT '✓ PlaintiffId → AppealCases';
END ELSE PRINT '← PlaintiffId في AppealCases موجود';

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('AppealCases') AND name='DefendantId')
BEGIN
    ALTER TABLE AppealCases ADD DefendantId UNIQUEIDENTIFIER NULL;
    ALTER TABLE AppealCases ADD CONSTRAINT FK_AC_Defendant
        FOREIGN KEY (DefendantId) REFERENCES Defendants(Id) ON DELETE SET NULL;
    PRINT '✓ DefendantId → AppealCases';
END ELSE PRINT '← DefendantId في AppealCases موجود';
GO

-- ══ SupremeCourtCases ══════════════════════════════════════════
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('SupremeCourtCases') AND name='PlaintiffId')
BEGIN
    ALTER TABLE SupremeCourtCases ADD PlaintiffId UNIQUEIDENTIFIER NULL;
    ALTER TABLE SupremeCourtCases ADD CONSTRAINT FK_SCC_Plaintiff
        FOREIGN KEY (PlaintiffId) REFERENCES Plaintiffs(Id) ON DELETE SET NULL;
    PRINT '✓ PlaintiffId → SupremeCourtCases';
END ELSE PRINT '← PlaintiffId في SupremeCourtCases موجود';

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('SupremeCourtCases') AND name='DefendantId')
BEGIN
    ALTER TABLE SupremeCourtCases ADD DefendantId UNIQUEIDENTIFIER NULL;
    ALTER TABLE SupremeCourtCases ADD CONSTRAINT FK_SCC_Defendant
        FOREIGN KEY (DefendantId) REFERENCES Defendants(Id) ON DELETE SET NULL;
    PRINT '✓ DefendantId → SupremeCourtCases';
END ELSE PRINT '← DefendantId في SupremeCourtCases موجود';
GO

PRINT '=== اكتمل التنفيذ ===';
