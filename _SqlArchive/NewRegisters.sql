-- =====================================================
-- جداول السجلات الجديدة
-- شغّله في SSMS على قاعدة LegalDB1
-- =====================================================
USE [LegalDB1];
GO

-- ═══════════════════════════════════════════════════
-- 1. سجل الصحائف المعلنة
-- ═══════════════════════════════════════════════════
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'AnnouncedSessions')
BEGIN
    CREATE TABLE [AnnouncedSessions] (
        [Id]                    uniqueidentifier NOT NULL DEFAULT NEWID(),
        [IncidentNumber]        nvarchar(200)    NOT NULL,
        [BranchId]              uniqueidentifier NULL,
        [PlaintiffName]         nvarchar(300)    NOT NULL DEFAULT N'',
        [DefendantName]         nvarchar(300)    NULL,
        [CourtId]               uniqueidentifier NULL,
        [LegalMemberId]         uniqueidentifier NULL,
        [PrimaryLawsuitNumber]  nvarchar(200)    NULL,
        [AppealNumber]          nvarchar(200)    NULL,
        [CassationNumber]       nvarchar(200)    NULL,
        [AnnouncementDate]      datetime2        NOT NULL DEFAULT GETDATE(),
        [RegistrationDate]      datetime2        NOT NULL DEFAULT GETDATE(),
        [SessionType]           nvarchar(200)    NULL,
        [JudgmentAmount]        decimal(18,3)    NULL,
        [ActionTaken]           nvarchar(500)    NULL,
        [Notes]                 nvarchar(max)    NULL,
        [Created]               datetime2        NOT NULL DEFAULT GETUTCDATE(),
        [Modified]              datetime2        NULL,
        CONSTRAINT [PK_AnnouncedSessions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AnnouncedSessions_Branches] FOREIGN KEY ([BranchId])      REFERENCES [Branches]([Id]) ON DELETE SET NULL,
        CONSTRAINT [FK_AnnouncedSessions_Courts]   FOREIGN KEY ([CourtId])       REFERENCES [Courts]([Id])   ON DELETE SET NULL,
        CONSTRAINT [FK_AnnouncedSessions_Members]  FOREIGN KEY ([LegalMemberId]) REFERENCES [LegalMembers]([Id]) ON DELETE NO ACTION
    );
    CREATE INDEX [IX_AnnouncedSessions_BranchId]     ON [AnnouncedSessions]([BranchId]);
    CREATE INDEX [IX_AnnouncedSessions_CourtId]      ON [AnnouncedSessions]([CourtId]);
    CREATE INDEX [IX_AnnouncedSessions_LegalMemberId] ON [AnnouncedSessions]([LegalMemberId]);
    PRINT 'Created: AnnouncedSessions';
END
ELSE PRINT 'Already exists: AnnouncedSessions';
GO

-- ═══════════════════════════════════════════════════
-- 2. سجل الأحكام المنفّذة
-- ═══════════════════════════════════════════════════
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'ExecutedJudgments')
BEGIN
    CREATE TABLE [ExecutedJudgments] (
        [Id]                    uniqueidentifier NOT NULL DEFAULT NEWID(),
        [IncidentNumber]        nvarchar(200)    NOT NULL,
        [BranchId]              uniqueidentifier NULL,
        [PlaintiffName]         nvarchar(300)    NOT NULL DEFAULT N'',
        [DefendantName]         nvarchar(300)    NULL,
        [CourtId]               uniqueidentifier NULL,
        [LegalMemberId]         uniqueidentifier NULL,
        [RegistrationDate]      datetime2        NOT NULL DEFAULT GETDATE(),
        [PrimaryLawsuitNumber]  nvarchar(200)    NULL,
        [AppealNumber]          nvarchar(200)    NULL,
        [ActionTaken]           nvarchar(500)    NULL,
        [JudgmentText]          nvarchar(500)    NULL,
        [JudgmentAmount]        decimal(18,3)    NULL,
        [Notes]                 nvarchar(max)    NULL,
        [Created]               datetime2        NOT NULL DEFAULT GETUTCDATE(),
        [Modified]              datetime2        NULL,
        CONSTRAINT [PK_ExecutedJudgments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ExecutedJudgments_Branches] FOREIGN KEY ([BranchId])      REFERENCES [Branches]([Id]) ON DELETE SET NULL,
        CONSTRAINT [FK_ExecutedJudgments_Courts]   FOREIGN KEY ([CourtId])       REFERENCES [Courts]([Id])   ON DELETE SET NULL,
        CONSTRAINT [FK_ExecutedJudgments_Members]  FOREIGN KEY ([LegalMemberId]) REFERENCES [LegalMembers]([Id]) ON DELETE NO ACTION
    );
    CREATE INDEX [IX_ExecutedJudgments_BranchId]     ON [ExecutedJudgments]([BranchId]);
    CREATE INDEX [IX_ExecutedJudgments_CourtId]      ON [ExecutedJudgments]([CourtId]);
    CREATE INDEX [IX_ExecutedJudgments_LegalMemberId] ON [ExecutedJudgments]([LegalMemberId]);
    PRINT 'Created: ExecutedJudgments';
END
ELSE PRINT 'Already exists: ExecutedJudgments';
GO

-- ═══════════════════════════════════════════════════
-- 3. سجل الأحكام لصالح وضد الشركة
-- ═══════════════════════════════════════════════════
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'CompanyVerdicts')
BEGIN
    CREATE TABLE [CompanyVerdicts] (
        [Id]                    uniqueidentifier NOT NULL DEFAULT NEWID(),
        [IncidentNumber]        nvarchar(200)    NOT NULL,
        [BranchId]              uniqueidentifier NULL,
        [PlaintiffName]         nvarchar(300)    NOT NULL DEFAULT N'',
        [DefendantName]         nvarchar(300)    NULL,
        [CourtId]               uniqueidentifier NULL,
        [LegalMemberId]         uniqueidentifier NULL,
        [RegistrationDate]      datetime2        NOT NULL DEFAULT GETDATE(),
        [PrimaryLawsuitNumber]  nvarchar(200)    NULL,
        [AppealNumber]          nvarchar(200)    NULL,
        [ActionTaken]           nvarchar(500)    NULL,
        [JudgmentText]          nvarchar(500)    NULL,
        [JudgmentAmount]        decimal(18,3)    NULL,
        [VerdictType]           nvarchar(50)     NOT NULL DEFAULT N'لصالح الشركة',
        [Notes]                 nvarchar(max)    NULL,
        [Created]               datetime2        NOT NULL DEFAULT GETUTCDATE(),
        [Modified]              datetime2        NULL,
        CONSTRAINT [PK_CompanyVerdicts] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CompanyVerdicts_Branches] FOREIGN KEY ([BranchId])      REFERENCES [Branches]([Id]) ON DELETE SET NULL,
        CONSTRAINT [FK_CompanyVerdicts_Courts]   FOREIGN KEY ([CourtId])       REFERENCES [Courts]([Id])   ON DELETE SET NULL,
        CONSTRAINT [FK_CompanyVerdicts_Members]  FOREIGN KEY ([LegalMemberId]) REFERENCES [LegalMembers]([Id]) ON DELETE NO ACTION
    );
    CREATE INDEX [IX_CompanyVerdicts_BranchId]     ON [CompanyVerdicts]([BranchId]);
    CREATE INDEX [IX_CompanyVerdicts_VerdictType]  ON [CompanyVerdicts]([VerdictType]);
    CREATE INDEX [IX_CompanyVerdicts_LegalMemberId] ON [CompanyVerdicts]([LegalMemberId]);
    PRINT 'Created: CompanyVerdicts';
END
ELSE PRINT 'Already exists: CompanyVerdicts';
GO

-- تسجيل الـ migration
IF NOT EXISTS (SELECT 1 FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20260609000010_AddRegisters')
BEGIN
    INSERT INTO [__EFMigrationsHistory] VALUES (N'20260609000010_AddRegisters', N'9.0.0');
    PRINT 'Migration registered: AddRegisters';
END
GO

PRINT '=== تم إنشاء جداول السجلات بنجاح ===';
