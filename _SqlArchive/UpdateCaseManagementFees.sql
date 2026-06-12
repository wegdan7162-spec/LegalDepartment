-- =====================================================
-- إعادة بناء جدول CaseManagementFees بالمخطط الصحيح
-- شغّله في SSMS على قاعدة LegalDB1
-- =====================================================
USE [LegalDB1];
GO

-- ── 1) إنشاء الجدول إن لم يكن موجوداً ─────────────────
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'CaseManagementFees') AND type = 'U')
BEGIN
    CREATE TABLE [CaseManagementFees] (
        [Id]                       uniqueidentifier  NOT NULL DEFAULT NEWID(),
        [IncidentNumber]           nvarchar(200)     NOT NULL DEFAULT N'',
        [SettlementCommittee]      nvarchar(500)     NULL,
        [CaseStage]                nvarchar(100)     NULL,
        [PlaintiffName]            nvarchar(300)     NOT NULL DEFAULT N'',
        [BranchId]                 uniqueidentifier  NULL,
        [Division]                 nvarchar(200)     NULL,
        [LegalMemberId]            uniqueidentifier  NULL,
        [CaseManagementFileNumber] nvarchar(200)     NULL,
        [PrimaryLawsuitNumber]     nvarchar(200)     NULL,
        [AppealNumber]             nvarchar(200)     NULL,
        [CassationNumber]          nvarchar(200)     NULL,
        [LetterDate]               datetime2         NULL,
        [RegistrationDate]         datetime2         NOT NULL DEFAULT GETDATE(),
        [ExecutionStatus]          nvarchar(200)     NULL,
        [AppealFees]               decimal(18,3)     NULL,
        [SupremeFees]              decimal(18,3)     NULL,
        [Notes]                    nvarchar(MAX)     NULL,
        [Created]                  datetime2         NULL,
        [Modified]                 datetime2         NULL,
        CONSTRAINT [PK_CaseManagementFees] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CaseManagementFees_Branches]
            FOREIGN KEY ([BranchId]) REFERENCES [Branches]([Id]) ON DELETE SET NULL,
        CONSTRAINT [FK_CaseManagementFees_LegalMembers]
            FOREIGN KEY ([LegalMemberId]) REFERENCES [LegalMembers]([Id]) ON DELETE NO ACTION
    );
    PRINT '=== تم إنشاء جدول CaseManagementFees بنجاح ===';
END
ELSE
BEGIN
    -- ── 2) الجدول موجود: أضف الأعمدة المفقودة فقط ──────────

    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('CaseManagementFees') AND name='IncidentNumber')
        ALTER TABLE [CaseManagementFees] ADD [IncidentNumber] nvarchar(200) NOT NULL DEFAULT N'';

    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('CaseManagementFees') AND name='SettlementCommittee')
        ALTER TABLE [CaseManagementFees] ADD [SettlementCommittee] nvarchar(500) NULL;

    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('CaseManagementFees') AND name='CaseStage')
        ALTER TABLE [CaseManagementFees] ADD [CaseStage] nvarchar(100) NULL;

    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('CaseManagementFees') AND name='PlaintiffName')
        ALTER TABLE [CaseManagementFees] ADD [PlaintiffName] nvarchar(300) NOT NULL DEFAULT N'';

    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('CaseManagementFees') AND name='BranchId')
    BEGIN
        ALTER TABLE [CaseManagementFees] ADD [BranchId] uniqueidentifier NULL;
        ALTER TABLE [CaseManagementFees] ADD CONSTRAINT [FK_CaseManagementFees_Branches]
            FOREIGN KEY ([BranchId]) REFERENCES [Branches]([Id]) ON DELETE SET NULL;
    END

    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('CaseManagementFees') AND name='Division')
        ALTER TABLE [CaseManagementFees] ADD [Division] nvarchar(200) NULL;

    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('CaseManagementFees') AND name='LegalMemberId')
    BEGIN
        ALTER TABLE [CaseManagementFees] ADD [LegalMemberId] uniqueidentifier NULL;
        ALTER TABLE [CaseManagementFees] ADD CONSTRAINT [FK_CaseManagementFees_LegalMembers]
            FOREIGN KEY ([LegalMemberId]) REFERENCES [LegalMembers]([Id]) ON DELETE NO ACTION;
    END

    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('CaseManagementFees') AND name='CaseManagementFileNumber')
        ALTER TABLE [CaseManagementFees] ADD [CaseManagementFileNumber] nvarchar(200) NULL;

    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('CaseManagementFees') AND name='PrimaryLawsuitNumber')
        ALTER TABLE [CaseManagementFees] ADD [PrimaryLawsuitNumber] nvarchar(200) NULL;

    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('CaseManagementFees') AND name='AppealNumber')
        ALTER TABLE [CaseManagementFees] ADD [AppealNumber] nvarchar(200) NULL;

    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('CaseManagementFees') AND name='CassationNumber')
        ALTER TABLE [CaseManagementFees] ADD [CassationNumber] nvarchar(200) NULL;

    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('CaseManagementFees') AND name='LetterDate')
        ALTER TABLE [CaseManagementFees] ADD [LetterDate] datetime2 NULL;

    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('CaseManagementFees') AND name='RegistrationDate')
        ALTER TABLE [CaseManagementFees] ADD [RegistrationDate] datetime2 NOT NULL DEFAULT GETDATE();

    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('CaseManagementFees') AND name='ExecutionStatus')
        ALTER TABLE [CaseManagementFees] ADD [ExecutionStatus] nvarchar(200) NULL;

    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('CaseManagementFees') AND name='AppealFees')
        ALTER TABLE [CaseManagementFees] ADD [AppealFees] decimal(18,3) NULL;

    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('CaseManagementFees') AND name='SupremeFees')
        ALTER TABLE [CaseManagementFees] ADD [SupremeFees] decimal(18,3) NULL;

    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('CaseManagementFees') AND name='Notes')
        ALTER TABLE [CaseManagementFees] ADD [Notes] nvarchar(MAX) NULL;

    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('CaseManagementFees') AND name='Created')
        ALTER TABLE [CaseManagementFees] ADD [Created] datetime2 NULL;

    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('CaseManagementFees') AND name='Modified')
        ALTER TABLE [CaseManagementFees] ADD [Modified] datetime2 NULL;

    -- ── 3) احذف الأعمدة القديمة التي لم تعد موجودة في الموديل ──

    -- حذف DefendantName (كانت في الإصدار القديم)
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('CaseManagementFees') AND name='DefendantName')
        ALTER TABLE [CaseManagementFees] DROP COLUMN [DefendantName];

    -- حذف CourtId والـ FK إن وُجدا
    IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name='FK_CaseManagementFees_Courts')
        ALTER TABLE [CaseManagementFees] DROP CONSTRAINT [FK_CaseManagementFees_Courts];
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('CaseManagementFees') AND name='CourtId')
        ALTER TABLE [CaseManagementFees] DROP COLUMN [CourtId];

    -- حذف SessionType
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('CaseManagementFees') AND name='SessionType')
        ALTER TABLE [CaseManagementFees] DROP COLUMN [SessionType];

    -- حذف JudgmentAmount
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('CaseManagementFees') AND name='JudgmentAmount')
        ALTER TABLE [CaseManagementFees] DROP COLUMN [JudgmentAmount];

    -- حذف ActionTaken
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('CaseManagementFees') AND name='ActionTaken')
        ALTER TABLE [CaseManagementFees] DROP COLUMN [ActionTaken];

    -- حذف LawyerName (إن كانت من إصدار سابق) — احذف الـ DEFAULT أولاً
    DECLARE @df_lawyer nvarchar(200);
    SELECT @df_lawyer = dc.name
    FROM sys.default_constraints dc
    JOIN sys.columns c ON dc.parent_object_id = c.object_id AND dc.parent_column_id = c.column_id
    WHERE c.object_id = OBJECT_ID('CaseManagementFees') AND c.name = 'LawyerName';
    IF @df_lawyer IS NOT NULL
        EXEC('ALTER TABLE [CaseManagementFees] DROP CONSTRAINT [' + @df_lawyer + ']');
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('CaseManagementFees') AND name='LawyerName')
        ALTER TABLE [CaseManagementFees] DROP COLUMN [LawyerName];

    -- حذف TotalFees / PaidAmount (إن كانت من إصدار سابق)
    DECLARE @df_total nvarchar(200);
    SELECT @df_total = dc.name
    FROM sys.default_constraints dc
    JOIN sys.columns c ON dc.parent_object_id = c.object_id AND dc.parent_column_id = c.column_id
    WHERE c.object_id = OBJECT_ID('CaseManagementFees') AND c.name = 'TotalFees';
    IF @df_total IS NOT NULL
        EXEC('ALTER TABLE [CaseManagementFees] DROP CONSTRAINT [' + @df_total + ']');
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('CaseManagementFees') AND name='TotalFees')
        ALTER TABLE [CaseManagementFees] DROP COLUMN [TotalFees];

    DECLARE @df_paid nvarchar(200);
    SELECT @df_paid = dc.name
    FROM sys.default_constraints dc
    JOIN sys.columns c ON dc.parent_object_id = c.object_id AND dc.parent_column_id = c.column_id
    WHERE c.object_id = OBJECT_ID('CaseManagementFees') AND c.name = 'PaidAmount';
    IF @df_paid IS NOT NULL
        EXEC('ALTER TABLE [CaseManagementFees] DROP CONSTRAINT [' + @df_paid + ']');
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('CaseManagementFees') AND name='PaidAmount')
        ALTER TABLE [CaseManagementFees] DROP COLUMN [PaidAmount];

    PRINT '=== تم تحديث جدول CaseManagementFees بنجاح ===';
END
GO
