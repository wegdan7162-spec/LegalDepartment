-- =====================================================
-- إعادة بناء جدول Treasuries بالمخطط الصحيح (منظومة الخزينة)
-- شغّله في SSMS على قاعدة LegalDB1
-- =====================================================
USE [LegalDB1];
GO

-- ── إذا الجدول غير موجود: أنشئه من الصفر ───────────
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id=OBJECT_ID(N'Treasuries') AND type='U')
BEGIN
    CREATE TABLE [Treasuries] (
        [Id]                   uniqueidentifier NOT NULL DEFAULT NEWID(),
        [IncidentNumber]       nvarchar(200)    NOT NULL DEFAULT N'',
        [BranchId]             uniqueidentifier NULL,
        [RegistrationDate]     datetime2        NOT NULL DEFAULT GETDATE(),
        [CourtId]              uniqueidentifier NULL,
        [CheckNumber]          nvarchar(200)    NULL,
        [PlaintiffId]          uniqueidentifier NULL,
        [LawsuitNumber]        nvarchar(200)    NULL,
        [BankId]               uniqueidentifier NULL,
        [SpendingPermitNumber] nvarchar(200)    NULL,
        [CheckAmount]          decimal(18,3)    NULL,
        [Notes]                nvarchar(MAX)    NULL,
        [Created]              datetime2        NULL,
        [Modified]             datetime2        NULL,
        CONSTRAINT [PK_Treasuries] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Treasuries_Branches]
            FOREIGN KEY ([BranchId])   REFERENCES [Branches]([Id])  ON DELETE SET NULL,
        CONSTRAINT [FK_Treasuries_Courts]
            FOREIGN KEY ([CourtId])    REFERENCES [Courts]([Id])    ON DELETE SET NULL,
        CONSTRAINT [FK_Treasuries_Plaintiffs]
            FOREIGN KEY ([PlaintiffId]) REFERENCES [Plaintiffs]([Id]) ON DELETE SET NULL,
        CONSTRAINT [FK_Treasuries_Banks]
            FOREIGN KEY ([BankId])     REFERENCES [Banks]([Id])     ON DELETE SET NULL
    );
    PRINT '=== تم إنشاء جدول Treasuries بنجاح ===';
END
ELSE
BEGIN
    -- ── الجدول موجود: احذف الأعمدة القديمة وأضف الجديدة ──

    -- احذف الأعمدة القديمة (TransactionType, Description, Amount, Reference)
    DECLARE @df nvarchar(200);

    -- TransactionType
    SELECT @df=dc.name FROM sys.default_constraints dc JOIN sys.columns c ON dc.parent_object_id=c.object_id AND dc.parent_column_id=c.column_id WHERE c.object_id=OBJECT_ID('Treasuries') AND c.name='TransactionType';
    IF @df IS NOT NULL EXEC('ALTER TABLE [Treasuries] DROP CONSTRAINT ['+@df+']');
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Treasuries') AND name='TransactionType')
        ALTER TABLE [Treasuries] DROP COLUMN [TransactionType];

    -- Description
    SELECT @df=dc.name FROM sys.default_constraints dc JOIN sys.columns c ON dc.parent_object_id=c.object_id AND dc.parent_column_id=c.column_id WHERE c.object_id=OBJECT_ID('Treasuries') AND c.name='Description';
    IF @df IS NOT NULL EXEC('ALTER TABLE [Treasuries] DROP CONSTRAINT ['+@df+']');
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Treasuries') AND name='Description')
        ALTER TABLE [Treasuries] DROP COLUMN [Description];

    -- Amount
    SELECT @df=dc.name FROM sys.default_constraints dc JOIN sys.columns c ON dc.parent_object_id=c.object_id AND dc.parent_column_id=c.column_id WHERE c.object_id=OBJECT_ID('Treasuries') AND c.name='Amount';
    IF @df IS NOT NULL EXEC('ALTER TABLE [Treasuries] DROP CONSTRAINT ['+@df+']');
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Treasuries') AND name='Amount')
        ALTER TABLE [Treasuries] DROP COLUMN [Amount];

    -- Reference
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Treasuries') AND name='Reference')
        ALTER TABLE [Treasuries] DROP COLUMN [Reference];

    -- TransactionDate
    SELECT @df=dc.name FROM sys.default_constraints dc JOIN sys.columns c ON dc.parent_object_id=c.object_id AND dc.parent_column_id=c.column_id WHERE c.object_id=OBJECT_ID('Treasuries') AND c.name='TransactionDate';
    IF @df IS NOT NULL EXEC('ALTER TABLE [Treasuries] DROP CONSTRAINT ['+@df+']');
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Treasuries') AND name='TransactionDate')
        ALTER TABLE [Treasuries] DROP COLUMN [TransactionDate];

    -- أضف الأعمدة الجديدة
    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Treasuries') AND name='IncidentNumber')
        ALTER TABLE [Treasuries] ADD [IncidentNumber] nvarchar(200) NOT NULL DEFAULT N'';

    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Treasuries') AND name='BranchId')
    BEGIN
        ALTER TABLE [Treasuries] ADD [BranchId] uniqueidentifier NULL;
        ALTER TABLE [Treasuries] ADD CONSTRAINT [FK_Treasuries_Branches]
            FOREIGN KEY ([BranchId]) REFERENCES [Branches]([Id]) ON DELETE SET NULL;
    END

    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Treasuries') AND name='RegistrationDate')
        ALTER TABLE [Treasuries] ADD [RegistrationDate] datetime2 NOT NULL DEFAULT GETDATE();

    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Treasuries') AND name='CourtId')
    BEGIN
        ALTER TABLE [Treasuries] ADD [CourtId] uniqueidentifier NULL;
        ALTER TABLE [Treasuries] ADD CONSTRAINT [FK_Treasuries_Courts]
            FOREIGN KEY ([CourtId]) REFERENCES [Courts]([Id]) ON DELETE SET NULL;
    END

    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Treasuries') AND name='CheckNumber')
        ALTER TABLE [Treasuries] ADD [CheckNumber] nvarchar(200) NULL;

    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Treasuries') AND name='PlaintiffId')
    BEGIN
        ALTER TABLE [Treasuries] ADD [PlaintiffId] uniqueidentifier NULL;
        ALTER TABLE [Treasuries] ADD CONSTRAINT [FK_Treasuries_Plaintiffs]
            FOREIGN KEY ([PlaintiffId]) REFERENCES [Plaintiffs]([Id]) ON DELETE SET NULL;
    END

    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Treasuries') AND name='LawsuitNumber')
        ALTER TABLE [Treasuries] ADD [LawsuitNumber] nvarchar(200) NULL;

    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Treasuries') AND name='BankId')
    BEGIN
        ALTER TABLE [Treasuries] ADD [BankId] uniqueidentifier NULL;
        ALTER TABLE [Treasuries] ADD CONSTRAINT [FK_Treasuries_Banks]
            FOREIGN KEY ([BankId]) REFERENCES [Banks]([Id]) ON DELETE SET NULL;
    END

    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Treasuries') AND name='SpendingPermitNumber')
        ALTER TABLE [Treasuries] ADD [SpendingPermitNumber] nvarchar(200) NULL;

    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Treasuries') AND name='CheckAmount')
        ALTER TABLE [Treasuries] ADD [CheckAmount] decimal(18,3) NULL;

    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Treasuries') AND name='Created')
        ALTER TABLE [Treasuries] ADD [Created] datetime2 NULL;

    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Treasuries') AND name='Modified')
        ALTER TABLE [Treasuries] ADD [Modified] datetime2 NULL;

    PRINT '=== تم تحديث جدول Treasuries بنجاح ===';
END
GO
