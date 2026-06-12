-- =============================================================
-- إضافة جدولَي الجهات المرسِلة والمستلِمة + أعمدة FK على MailRecords
-- شغّلي هذا الملف في SSMS على قاعدة LegalDB1
-- =============================================================
USE LegalDB1;
GO

-- 1. الجهات المرسِلة (بريد وارد)
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME='SendingParties')
BEGIN
    CREATE TABLE SendingParties (
        Id        UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
        PartyName NVARCHAR(300)    NOT NULL,
        Notes     NVARCHAR(MAX)    NULL,
        Created   DATETIME2        NOT NULL DEFAULT GETUTCDATE(),
        Modified  DATETIME2        NULL
    );
    PRINT '✓ SendingParties';
END ELSE PRINT '← SendingParties موجودة';
GO

-- 2. الجهات المستلِمة (بريد صادر)
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME='ReceivingParties')
BEGIN
    CREATE TABLE ReceivingParties (
        Id        UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
        PartyName NVARCHAR(300)    NOT NULL,
        Notes     NVARCHAR(MAX)    NULL,
        Created   DATETIME2        NOT NULL DEFAULT GETUTCDATE(),
        Modified  DATETIME2        NULL
    );
    PRINT '✓ ReceivingParties';
END ELSE PRINT '← ReceivingParties موجودة';
GO

-- 3. SendingPartyId على MailRecords
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('MailRecords') AND name='SendingPartyId')
BEGIN
    ALTER TABLE MailRecords ADD SendingPartyId UNIQUEIDENTIFIER NULL;
    ALTER TABLE MailRecords ADD CONSTRAINT FK_MR_SendingParty
        FOREIGN KEY (SendingPartyId) REFERENCES SendingParties(Id) ON DELETE SET NULL;
    PRINT '✓ SendingPartyId → MailRecords';
END ELSE PRINT '← SendingPartyId في MailRecords موجود';
GO

-- 4. ReceivingPartyId على MailRecords
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('MailRecords') AND name='ReceivingPartyId')
BEGIN
    ALTER TABLE MailRecords ADD ReceivingPartyId UNIQUEIDENTIFIER NULL;
    ALTER TABLE MailRecords ADD CONSTRAINT FK_MR_ReceivingParty
        FOREIGN KEY (ReceivingPartyId) REFERENCES ReceivingParties(Id) ON DELETE SET NULL;
    PRINT '✓ ReceivingPartyId → MailRecords';
END ELSE PRINT '← ReceivingPartyId في MailRecords موجود';
GO

-- 5. تسجيل في EF Migration History
IF NOT EXISTS (SELECT 1 FROM [__EFMigrationsHistory] WHERE MigrationId='20260611000003_AddMailParties')
    INSERT INTO [__EFMigrationsHistory] VALUES ('20260611000003_AddMailParties','9.0.10');
GO

PRINT '=== اكتمل التنفيذ ===';
