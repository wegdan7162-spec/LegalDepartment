using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using LegalDepatment.Models;

#nullable disable

namespace LegalDepatment.Migrations
{
    /// <summary>
    /// Migration مجمّع يضم كل سكربتات SQL اليدوية التي كانت تُنفَّذ في SSMS.
    /// كل الأوامر idempotent (محمية بـ IF NOT EXISTS) — آمن على قاعدة موجودة أو جديدة.
    /// الترتيب = نفس الترتيب الزمني الذي نُفِّذت به على LegalDB1.
    /// </summary>
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20260611120000_ConvertSqlScriptsToMigrations")]
    public partial class ConvertSqlScriptsToMigrations : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ═══════════ 1/17: CreateNewTables.sql ═══════════
            migrationBuilder.Sql(@"
-- Treasuries (الخزينة)
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Treasuries')
BEGIN
    CREATE TABLE [Treasuries] (
        [Id]              uniqueidentifier NOT NULL DEFAULT NEWID(),
        [TransactionDate] datetime2        NOT NULL,
        [TransactionType] nvarchar(50)     NOT NULL,
        [Description]     nvarchar(500)    NOT NULL,
        [Amount]          decimal(18,3)    NOT NULL,
        [Reference]       nvarchar(200)    NULL,
        [Notes]           nvarchar(max)    NULL,
        [Created]         datetime2        NOT NULL DEFAULT GETUTCDATE(),
        [Modified]        datetime2        NULL,
        CONSTRAINT [PK_Treasuries] PRIMARY KEY ([Id])
    );
    PRINT 'Created: Treasuries';
END
ELSE PRINT 'Already exists: Treasuries';
");

            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'LegalOpinions')
BEGIN
    CREATE TABLE [LegalOpinions] (
        [Id]              uniqueidentifier NOT NULL DEFAULT NEWID(),
        [OpinionNumber]   nvarchar(100)    NOT NULL,
        [Subject]         nvarchar(500)    NOT NULL,
        [RequestingParty] nvarchar(300)    NULL,
        [RequestDate]     datetime2        NOT NULL DEFAULT GETUTCDATE(),
        [OpinionDate]     datetime2        NULL,
        [PreparedBy]      nvarchar(200)    NULL,
        [Content]         nvarchar(max)    NULL,
        [Status]          nvarchar(50)     NOT NULL DEFAULT N'جديد',
        [Created]         datetime2        NOT NULL DEFAULT GETUTCDATE(),
        [Modified]        datetime2        NULL,
        CONSTRAINT [PK_LegalOpinions] PRIMARY KEY ([Id])
    );
    PRINT 'Created: LegalOpinions';
END
ELSE PRINT 'Already exists: LegalOpinions';
");

            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'LegalDecisions')
BEGIN
    CREATE TABLE [LegalDecisions] (
        [Id]             uniqueidentifier NOT NULL DEFAULT NEWID(),
        [DecisionNumber] nvarchar(100)    NOT NULL,
        [Title]          nvarchar(500)    NOT NULL,
        [DecisionDate]   datetime2        NOT NULL DEFAULT GETUTCDATE(),
        [IssuedBy]       nvarchar(200)    NULL,
        [Content]        nvarchar(max)    NULL,
        [Status]         nvarchar(50)     NOT NULL DEFAULT N'نافذ',
        [Created]        datetime2        NOT NULL DEFAULT GETUTCDATE(),
        [Modified]       datetime2        NULL,
        CONSTRAINT [PK_LegalDecisions] PRIMARY KEY ([Id])
    );
    PRINT 'Created: LegalDecisions';
END
ELSE PRINT 'Already exists: LegalDecisions';
");

            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Contracts')
BEGIN
    CREATE TABLE [Contracts] (
        [Id]             uniqueidentifier NOT NULL DEFAULT NEWID(),
        [ContractNumber] nvarchar(100)    NOT NULL,
        [Title]          nvarchar(500)    NOT NULL,
        [ContractDate]   datetime2        NOT NULL DEFAULT GETUTCDATE(),
        [ExpiryDate]     datetime2        NULL,
        [PartyA]         nvarchar(300)    NULL,
        [PartyB]         nvarchar(300)    NULL,
        [Value]          decimal(18,3)    NULL,
        [Status]         nvarchar(50)     NOT NULL DEFAULT N'ساري',
        [Notes]          nvarchar(max)    NULL,
        [Created]        datetime2        NOT NULL DEFAULT GETUTCDATE(),
        [Modified]       datetime2        NULL,
        CONSTRAINT [PK_Contracts] PRIMARY KEY ([Id])
    );
    PRINT 'Created: Contracts';
END
ELSE PRINT 'Already exists: Contracts';
");

            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'DeletedRecords')
BEGIN
    CREATE TABLE [DeletedRecords] (
        [Id]         uniqueidentifier NOT NULL DEFAULT NEWID(),
        [EntityType] nvarchar(100)    NOT NULL,
        [EntityName] nvarchar(500)    NOT NULL,
        [DeletedBy]  nvarchar(200)    NULL,
        [DeletedAt]  datetime2        NOT NULL DEFAULT GETUTCDATE(),
        [Reason]     nvarchar(500)    NULL,
        [Created]    datetime2        NOT NULL DEFAULT GETUTCDATE(),
        [Modified]   datetime2        NULL,
        CONSTRAINT [PK_DeletedRecords] PRIMARY KEY ([Id])
    );
    PRINT 'Created: DeletedRecords';
END
ELSE PRINT 'Already exists: DeletedRecords';
");

            migrationBuilder.Sql(@"
-- تسجيل الـ migration
IF NOT EXISTS (SELECT 1 FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20260609000003_AddNewModules')
BEGIN
    INSERT INTO [__EFMigrationsHistory] VALUES (N'20260609000003_AddNewModules', N'9.0.0');
    PRINT 'Migration registered';
END
");

            migrationBuilder.Sql(@"
PRINT '=== تم إنشاء الجداول بنجاح ===';
");

            // ═══════════ 2/17: ApplyMigrations.sql ═══════════
            migrationBuilder.Sql(@"
-- =====================================================
-- Migration: AddLawsuit  (20260608000002)
-- =====================================================
IF NOT EXISTS (SELECT 1 FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20260608000002_AddLawsuit')
BEGIN
    IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Lawsuits')
    BEGIN
        CREATE TABLE [Lawsuits] (
            [Id]                uniqueidentifier NOT NULL DEFAULT NEWID(),
            [IncidentNumber]    nvarchar(200)    NOT NULL,
            [CaseNumber]        nvarchar(200)    NULL,
            [RegistrationDate]  datetime2        NOT NULL,
            [CaseYear]          int              NOT NULL,
            [PlaintiffId]       uniqueidentifier NULL,
            [LawyerId]          uniqueidentifier NULL,
            [BranchId]          uniqueidentifier NULL,
            [CourtId]           uniqueidentifier NULL,
            [ConcernedEntityId] uniqueidentifier NULL,
            [CaseType]          nvarchar(100)    NULL,
            [CourtLevel]        nvarchar(100)    NULL,
            [Status]            nvarchar(100)    NOT NULL DEFAULT N'نشطة',
            [ClaimAmount]       decimal(18,3)    NULL,
            [JudgmentAmount]    decimal(18,3)    NULL,
            [NextHearingDate]   datetime2        NULL,
            [LastHearingResult] nvarchar(500)    NULL,
            [Notes]             nvarchar(max)    NULL,
            [Created]           datetime2        NOT NULL DEFAULT GETUTCDATE(),
            [Modified]          datetime2        NULL,
            CONSTRAINT [PK_Lawsuits] PRIMARY KEY ([Id])
        );

        -- Foreign Keys (مشروطة بوجود الجداول المرجعية)
        IF OBJECT_ID('Plaintiffs') IS NOT NULL
            ALTER TABLE [Lawsuits] ADD CONSTRAINT [FK_Lawsuits_Plaintiffs]
                FOREIGN KEY ([PlaintiffId]) REFERENCES [Plaintiffs]([Id]) ON DELETE SET NULL;

        IF OBJECT_ID('Lawyers') IS NOT NULL
            ALTER TABLE [Lawsuits] ADD CONSTRAINT [FK_Lawsuits_Lawyers]
                FOREIGN KEY ([LawyerId]) REFERENCES [Lawyers]([Id]) ON DELETE SET NULL;

        IF OBJECT_ID('Branches') IS NOT NULL
            ALTER TABLE [Lawsuits] ADD CONSTRAINT [FK_Lawsuits_Branches]
                FOREIGN KEY ([BranchId]) REFERENCES [Branches]([Id]) ON DELETE SET NULL;

        IF OBJECT_ID('Courts') IS NOT NULL
            ALTER TABLE [Lawsuits] ADD CONSTRAINT [FK_Lawsuits_Courts]
                FOREIGN KEY ([CourtId]) REFERENCES [Courts]([Id]) ON DELETE SET NULL;

        IF OBJECT_ID('ConcernedEntities') IS NOT NULL
            ALTER TABLE [Lawsuits] ADD CONSTRAINT [FK_Lawsuits_ConcernedEntities]
                FOREIGN KEY ([ConcernedEntityId]) REFERENCES [ConcernedEntities]([Id]) ON DELETE SET NULL;

        CREATE INDEX [IX_Lawsuits_PlaintiffId]       ON [Lawsuits]([PlaintiffId]);
        CREATE INDEX [IX_Lawsuits_LawyerId]           ON [Lawsuits]([LawyerId]);
        CREATE INDEX [IX_Lawsuits_BranchId]           ON [Lawsuits]([BranchId]);
        CREATE INDEX [IX_Lawsuits_CourtId]            ON [Lawsuits]([CourtId]);
        CREATE INDEX [IX_Lawsuits_ConcernedEntityId]  ON [Lawsuits]([ConcernedEntityId]);
        CREATE INDEX [IX_Lawsuits_Status]             ON [Lawsuits]([Status]);

        PRINT 'Created table Lawsuits';
    END
    ELSE PRINT 'Table Lawsuits already exists';

    INSERT INTO [__EFMigrationsHistory] VALUES (N'20260608000002_AddLawsuit', N'8.0.0');
    PRINT 'Migration AddLawsuit registered';
END
ELSE PRINT 'Migration AddLawsuit already applied';
");

            migrationBuilder.Sql(@"
-- =====================================================
-- Migration: AddLookupTables  (20260608000003)
-- =====================================================
IF NOT EXISTS (SELECT 1 FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20260608000003_AddLookupTables')
BEGIN
    -- LegalDivisions
    IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'LegalDivisions')
    BEGIN
        CREATE TABLE [LegalDivisions] (
            [Id]          uniqueidentifier NOT NULL DEFAULT NEWID(),
            [DivisionName] nvarchar(200)   NOT NULL,
            [Created]     datetime2        NOT NULL,
            [Modified]    datetime2        NULL,
            CONSTRAINT [PK_LegalDivisions] PRIMARY KEY ([Id])
        );
        PRINT 'Created table LegalDivisions';
    END

    -- Banks
    IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Banks')
    BEGIN
        CREATE TABLE [Banks] (
            [Id]       uniqueidentifier NOT NULL DEFAULT NEWID(),
            [BankName] nvarchar(200)    NOT NULL,
            [Created]  datetime2        NOT NULL,
            [Modified] datetime2        NULL,
            CONSTRAINT [PK_Banks] PRIMARY KEY ([Id])
        );
        PRINT 'Created table Banks';
    END

    -- Defendants
    IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Defendants')
    BEGIN
        CREATE TABLE [Defendants] (
            [Id]           uniqueidentifier NOT NULL DEFAULT NEWID(),
            [DefendantName] nvarchar(300)   NOT NULL,
            [Created]      datetime2        NOT NULL,
            [Modified]     datetime2        NULL,
            CONSTRAINT [PK_Defendants] PRIMARY KEY ([Id])
        );
        PRINT 'Created table Defendants';
    END

    -- LegalMembers
    IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'LegalMembers')
    BEGIN
        CREATE TABLE [LegalMembers] (
            [Id]            uniqueidentifier NOT NULL DEFAULT NEWID(),
            [MemberName]    nvarchar(300)    NOT NULL,
            [Specialization] nvarchar(200)   NULL,
            [Created]       datetime2        NOT NULL,
            [Modified]      datetime2        NULL,
            CONSTRAINT [PK_LegalMembers] PRIMARY KEY ([Id])
        );
        PRINT 'Created table LegalMembers';
    END

    -- PrivateLawyers
    IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'PrivateLawyers')
    BEGIN
        CREATE TABLE [PrivateLawyers] (
            [Id]            uniqueidentifier NOT NULL DEFAULT NEWID(),
            [LawyerName]    nvarchar(300)    NOT NULL,
            [Phone]         nvarchar(50)     NULL,
            [Specialization] nvarchar(200)   NULL,
            [LicenseNumber] nvarchar(100)    NULL,
            [Notes]         nvarchar(max)    NULL,
            [Created]       datetime2        NOT NULL,
            [Modified]      datetime2        NULL,
            CONSTRAINT [PK_PrivateLawyers] PRIMARY KEY ([Id])
        );
        PRINT 'Created table PrivateLawyers';
    END

    -- StaffRoles
    IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'StaffRoles')
    BEGIN
        CREATE TABLE [StaffRoles] (
            [Id]          uniqueidentifier NOT NULL DEFAULT NEWID(),
            [RoleName]    nvarchar(200)    NOT NULL,
            [Description] nvarchar(500)    NULL,
            [Created]     datetime2        NOT NULL,
            [Modified]    datetime2        NULL,
            CONSTRAINT [PK_StaffRoles] PRIMARY KEY ([Id])
        );
        PRINT 'Created table StaffRoles';
    END

    -- Treasuries
    IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Treasuries')
    BEGIN
        CREATE TABLE [Treasuries] (
            [Id]              uniqueidentifier NOT NULL DEFAULT NEWID(),
            [TransactionDate] datetime2        NOT NULL,
            [TransactionType] nvarchar(50)     NOT NULL,
            [Description]     nvarchar(500)    NOT NULL,
            [Amount]          decimal(18,3)    NOT NULL,
            [Reference]       nvarchar(200)    NULL,
            [Notes]           nvarchar(max)    NULL,
            [Created]         datetime2        NOT NULL,
            [Modified]        datetime2        NULL,
            CONSTRAINT [PK_Treasuries] PRIMARY KEY ([Id])
        );
        PRINT 'Created table Treasuries';
    END

    -- Consultations
    IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Consultations')
    BEGIN
        CREATE TABLE [Consultations] (
            [Id]             uniqueidentifier NOT NULL DEFAULT NEWID(),
            [RequestDate]    datetime2        NOT NULL,
            [RequestingParty] nvarchar(300)   NOT NULL,
            [Subject]        nvarchar(500)    NOT NULL,
            [Status]         nvarchar(50)     NOT NULL,
            [AssignedTo]     nvarchar(200)    NULL,
            [ResponseDate]   datetime2        NULL,
            [Response]       nvarchar(max)    NULL,
            [Notes]          nvarchar(max)    NULL,
            [Created]        datetime2        NOT NULL,
            [Modified]       datetime2        NULL,
            CONSTRAINT [PK_Consultations] PRIMARY KEY ([Id])
        );
        PRINT 'Created table Consultations';
    END

    -- DocumentRecords
    IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'DocumentRecords')
    BEGIN
        CREATE TABLE [DocumentRecords] (
            [Id]               uniqueidentifier NOT NULL DEFAULT NEWID(),
            [DocumentNumber]   nvarchar(100)    NOT NULL,
            [DocumentDate]     datetime2        NOT NULL,
            [Title]            nvarchar(500)    NOT NULL,
            [DocumentType]     nvarchar(100)    NULL,
            [IssuingAuthority] nvarchar(300)    NULL,
            [Notes]            nvarchar(max)    NULL,
            [Created]          datetime2        NOT NULL,
            [Modified]         datetime2        NULL,
            CONSTRAINT [PK_DocumentRecords] PRIMARY KEY ([Id])
        );
        PRINT 'Created table DocumentRecords';
    END

    -- MailRecords
    IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'MailRecords')
    BEGIN
        CREATE TABLE [MailRecords] (
            [Id]         uniqueidentifier NOT NULL DEFAULT NEWID(),
            [MailNumber] nvarchar(100)    NOT NULL,
            [MailDate]   datetime2        NOT NULL,
            [Direction]  nvarchar(20)     NOT NULL,
            [Subject]    nvarchar(500)    NOT NULL,
            [FromTo]     nvarchar(300)    NULL,
            [HandledBy]  nvarchar(200)    NULL,
            [Notes]      nvarchar(max)    NULL,
            [Created]    datetime2        NOT NULL,
            [Modified]   datetime2        NULL,
            CONSTRAINT [PK_MailRecords] PRIMARY KEY ([Id])
        );
        PRINT 'Created table MailRecords';
    END

    INSERT INTO [__EFMigrationsHistory] VALUES (N'20260608000003_AddLookupTables', N'8.0.0');
    PRINT 'Migration AddLookupTables registered';
END
ELSE PRINT 'Migration AddLookupTables already applied';
");

            migrationBuilder.Sql(@"
-- =====================================================
-- Migration: AddUserJobTitleAndFullName  (20260609000001)
-- =====================================================
IF NOT EXISTS (SELECT 1 FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20260609000001_AddUserJobTitleAndFullName')
BEGIN
    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'AspNetUsers') AND name = 'FullName')
        ALTER TABLE [AspNetUsers] ADD [FullName] nvarchar(100) NULL;

    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'AspNetUsers') AND name = 'JobTitle')
        ALTER TABLE [AspNetUsers] ADD [JobTitle] int NULL;

    INSERT INTO [__EFMigrationsHistory] VALUES (N'20260609000001_AddUserJobTitleAndFullName', N'8.0.0');
    PRINT 'Migration AddUserJobTitleAndFullName registered';
END
ELSE PRINT 'Migration AddUserJobTitleAndFullName already applied';
");

            migrationBuilder.Sql(@"
-- =====================================================
-- Migration: AddLegalMemberExpansionAndSessions  (20260609000002)
-- =====================================================
IF NOT EXISTS (SELECT 1 FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20260609000002_AddLegalMemberExpansionAndSessions')
BEGIN
    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'LegalMembers') AND name = 'PhoneNumber')
        ALTER TABLE [LegalMembers] ADD [PhoneNumber] nvarchar(20) NULL;

    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'LegalMembers') AND name = 'UserId')
        ALTER TABLE [LegalMembers] ADD [UserId] nvarchar(450) NULL;

    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'LegalMembers') AND name = 'CasesWon')
        ALTER TABLE [LegalMembers] ADD [CasesWon] int NOT NULL DEFAULT 0;

    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'LegalMembers') AND name = 'CasesLost')
        ALTER TABLE [LegalMembers] ADD [CasesLost] int NOT NULL DEFAULT 0;

    IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_LegalMembers_AspNetUsers_UserId')
        ALTER TABLE [LegalMembers] ADD CONSTRAINT [FK_LegalMembers_AspNetUsers_UserId]
            FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers]([Id]) ON DELETE NO ACTION;

    IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'MemberCourtDivisions')
    BEGIN
        CREATE TABLE [MemberCourtDivisions] (
            [Id]            uniqueidentifier NOT NULL DEFAULT NEWID(),
            [DivisionName]  nvarchar(150)    NOT NULL,
            [LegalMemberId] uniqueidentifier NOT NULL,
            [Created]       datetime2        NOT NULL,
            [Modified]      datetime2        NULL,
            CONSTRAINT [PK_MemberCourtDivisions] PRIMARY KEY ([Id]),
            CONSTRAINT [FK_MemberCourtDivisions_LegalMembers]
                FOREIGN KEY ([LegalMemberId]) REFERENCES [LegalMembers]([Id]) ON DELETE CASCADE
        );
        CREATE INDEX [IX_MemberCourtDivisions_LegalMemberId] ON [MemberCourtDivisions]([LegalMemberId]);
        PRINT 'Created table MemberCourtDivisions';
    END

    IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'SessionAttendances')
    BEGIN
        CREATE TABLE [SessionAttendances] (
            [Id]            uniqueidentifier NOT NULL DEFAULT NEWID(),
            [SessionDate]   datetime2        NOT NULL,
            [SessionType]   int              NOT NULL,
            [Notes]         nvarchar(500)    NULL,
            [CaseReference] nvarchar(200)    NULL,
            [LegalMemberId] uniqueidentifier NOT NULL,
            [Created]       datetime2        NOT NULL,
            [Modified]      datetime2        NULL,
            CONSTRAINT [PK_SessionAttendances] PRIMARY KEY ([Id]),
            CONSTRAINT [FK_SessionAttendances_LegalMembers]
                FOREIGN KEY ([LegalMemberId]) REFERENCES [LegalMembers]([Id]) ON DELETE CASCADE
        );
        CREATE INDEX [IX_SessionAttendances_LegalMemberId] ON [SessionAttendances]([LegalMemberId]);
        PRINT 'Created table SessionAttendances';
    END

    INSERT INTO [__EFMigrationsHistory] VALUES (N'20260609000002_AddLegalMemberExpansionAndSessions', N'8.0.0');
    PRINT 'Migration AddLegalMemberExpansionAndSessions registered';
END
ELSE PRINT 'Migration AddLegalMemberExpansionAndSessions already applied';
");

            migrationBuilder.Sql(@"
-- =====================================================
-- Migration: AddLegalOpinionsDecisionsContractsTrash  (20260609000003)
-- =====================================================
IF NOT EXISTS (SELECT 1 FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20260609000003_AddNewModules')
BEGIN
    -- LegalOpinions
    IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'LegalOpinions')
    BEGIN
        CREATE TABLE [LegalOpinions] (
            [Id]             uniqueidentifier NOT NULL DEFAULT NEWID(),
            [OpinionNumber]  nvarchar(100)    NOT NULL,
            [Subject]        nvarchar(500)    NOT NULL,
            [RequestingParty] nvarchar(300)   NULL,
            [RequestDate]    datetime2        NOT NULL DEFAULT GETUTCDATE(),
            [OpinionDate]    datetime2        NULL,
            [PreparedBy]     nvarchar(200)    NULL,
            [Content]        nvarchar(max)    NULL,
            [Status]         nvarchar(50)     NOT NULL DEFAULT N'جديد',
            [Created]        datetime2        NOT NULL DEFAULT GETUTCDATE(),
            [Modified]       datetime2        NULL,
            CONSTRAINT [PK_LegalOpinions] PRIMARY KEY ([Id])
        );
        PRINT 'Created table LegalOpinions';
    END

    -- LegalDecisions
    IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'LegalDecisions')
    BEGIN
        CREATE TABLE [LegalDecisions] (
            [Id]             uniqueidentifier NOT NULL DEFAULT NEWID(),
            [DecisionNumber] nvarchar(100)    NOT NULL,
            [Title]          nvarchar(500)    NOT NULL,
            [DecisionDate]   datetime2        NOT NULL DEFAULT GETUTCDATE(),
            [IssuedBy]       nvarchar(200)    NULL,
            [Content]        nvarchar(max)    NULL,
            [Status]         nvarchar(50)     NOT NULL DEFAULT N'نافذ',
            [Created]        datetime2        NOT NULL DEFAULT GETUTCDATE(),
            [Modified]       datetime2        NULL,
            CONSTRAINT [PK_LegalDecisions] PRIMARY KEY ([Id])
        );
        PRINT 'Created table LegalDecisions';
    END

    -- Contracts
    IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Contracts')
    BEGIN
        CREATE TABLE [Contracts] (
            [Id]             uniqueidentifier NOT NULL DEFAULT NEWID(),
            [ContractNumber] nvarchar(100)    NOT NULL,
            [Title]          nvarchar(500)    NOT NULL,
            [ContractDate]   datetime2        NOT NULL DEFAULT GETUTCDATE(),
            [ExpiryDate]     datetime2        NULL,
            [PartyA]         nvarchar(300)    NULL,
            [PartyB]         nvarchar(300)    NULL,
            [Value]          decimal(18,3)    NULL,
            [Status]         nvarchar(50)     NOT NULL DEFAULT N'ساري',
            [Notes]          nvarchar(max)    NULL,
            [Created]        datetime2        NOT NULL DEFAULT GETUTCDATE(),
            [Modified]       datetime2        NULL,
            CONSTRAINT [PK_Contracts] PRIMARY KEY ([Id])
        );
        PRINT 'Created table Contracts';
    END

    -- DeletedRecords (سلة المحذوفات)
    IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'DeletedRecords')
    BEGIN
        CREATE TABLE [DeletedRecords] (
            [Id]         uniqueidentifier NOT NULL DEFAULT NEWID(),
            [EntityType] nvarchar(100)    NOT NULL,
            [EntityName] nvarchar(500)    NOT NULL,
            [DeletedBy]  nvarchar(200)    NULL,
            [DeletedAt]  datetime2        NOT NULL DEFAULT GETUTCDATE(),
            [Reason]     nvarchar(500)    NULL,
            [Created]    datetime2        NOT NULL DEFAULT GETUTCDATE(),
            [Modified]   datetime2        NULL,
            CONSTRAINT [PK_DeletedRecords] PRIMARY KEY ([Id])
        );
        PRINT 'Created table DeletedRecords';
    END

    INSERT INTO [__EFMigrationsHistory] VALUES (N'20260609000003_AddNewModules', N'9.0.0');
    PRINT 'Migration AddNewModules registered';
END
ELSE PRINT 'Migration AddNewModules already applied';
");

            migrationBuilder.Sql(@"
PRINT '=== اكتمل تطبيق جميع الـ Migrations ===';
");

            // ═══════════ 3/17: NewRegisters.sql ═══════════
            migrationBuilder.Sql(@"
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
");

            migrationBuilder.Sql(@"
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
");

            migrationBuilder.Sql(@"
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
");

            migrationBuilder.Sql(@"
-- تسجيل الـ migration
IF NOT EXISTS (SELECT 1 FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20260609000010_AddRegisters')
BEGIN
    INSERT INTO [__EFMigrationsHistory] VALUES (N'20260609000010_AddRegisters', N'9.0.0');
    PRINT 'Migration registered: AddRegisters';
END
");

            migrationBuilder.Sql(@"
PRINT '=== تم إنشاء جداول السجلات بنجاح ===';
");

            // ═══════════ 4/17: NewPages.sql ═══════════
            migrationBuilder.Sql(@"
-- ═══════════════════════════════════════════════════
-- 1. القضايا الاستئنافية
-- ═══════════════════════════════════════════════════
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'AppealCases')
BEGIN
    CREATE TABLE [AppealCases] (
        [Id]                    uniqueidentifier NOT NULL DEFAULT NEWID(),
        [IncidentNumber]        nvarchar(200)    NOT NULL,
        [AppealCaseNumber]      nvarchar(200)    NULL,
        [RegistrationDate]      datetime2        NOT NULL DEFAULT GETDATE(),
        [BranchId]              uniqueidentifier NULL,
        [CourtId]               uniqueidentifier NULL,
        [LegalMemberId]         uniqueidentifier NULL,
        [PlaintiffName]         nvarchar(300)    NOT NULL DEFAULT N'',
        [DefendantName]         nvarchar(300)    NULL,
        [PrimaryLawsuitNumber]  nvarchar(200)    NULL,
        [CaseType]              nvarchar(100)    NULL,
        [ClaimAmount]           decimal(18,3)    NULL,
        [JudgmentAmount]        decimal(18,3)    NULL,
        [NextHearingDate]       datetime2        NULL,
        [LastHearingResult]     nvarchar(500)    NULL,
        [Status]                nvarchar(50)     NOT NULL DEFAULT N'نشطة',
        [Notes]                 nvarchar(max)    NULL,
        [Created]               datetime2        NOT NULL DEFAULT GETUTCDATE(),
        [Modified]              datetime2        NULL,
        CONSTRAINT [PK_AppealCases] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AppealCases_Branches]     FOREIGN KEY ([BranchId])      REFERENCES [Branches]([Id])     ON DELETE SET NULL,
        CONSTRAINT [FK_AppealCases_Courts]       FOREIGN KEY ([CourtId])       REFERENCES [Courts]([Id])       ON DELETE SET NULL,
        CONSTRAINT [FK_AppealCases_LegalMembers] FOREIGN KEY ([LegalMemberId]) REFERENCES [LegalMembers]([Id]) ON DELETE NO ACTION
    );
    CREATE INDEX [IX_AppealCases_BranchId]     ON [AppealCases]([BranchId]);
    CREATE INDEX [IX_AppealCases_Status]        ON [AppealCases]([Status]);
    PRINT 'Created: AppealCases';
END
ELSE PRINT 'Already exists: AppealCases';
");

            migrationBuilder.Sql(@"
-- ═══════════════════════════════════════════════════
-- 2. الطعون - المحكمة العليا
-- ═══════════════════════════════════════════════════
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'SupremeCourtCases')
BEGIN
    CREATE TABLE [SupremeCourtCases] (
        [Id]                    uniqueidentifier NOT NULL DEFAULT NEWID(),
        [IncidentNumber]        nvarchar(200)    NOT NULL,
        [CassationNumber]       nvarchar(200)    NULL,
        [AppealCaseNumber]      nvarchar(200)    NULL,
        [RegistrationDate]      datetime2        NOT NULL DEFAULT GETDATE(),
        [BranchId]              uniqueidentifier NULL,
        [CourtId]               uniqueidentifier NULL,
        [LegalMemberId]         uniqueidentifier NULL,
        [PlaintiffName]         nvarchar(300)    NOT NULL DEFAULT N'',
        [DefendantName]         nvarchar(300)    NULL,
        [PrimaryLawsuitNumber]  nvarchar(200)    NULL,
        [CaseType]              nvarchar(100)    NULL,
        [ClaimAmount]           decimal(18,3)    NULL,
        [JudgmentAmount]        decimal(18,3)    NULL,
        [NextHearingDate]       datetime2        NULL,
        [LastHearingResult]     nvarchar(500)    NULL,
        [Status]                nvarchar(50)     NOT NULL DEFAULT N'نشطة',
        [Notes]                 nvarchar(max)    NULL,
        [Created]               datetime2        NOT NULL DEFAULT GETUTCDATE(),
        [Modified]              datetime2        NULL,
        CONSTRAINT [PK_SupremeCourtCases] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SupremeCourt_Branches]     FOREIGN KEY ([BranchId])      REFERENCES [Branches]([Id])     ON DELETE SET NULL,
        CONSTRAINT [FK_SupremeCourt_Courts]       FOREIGN KEY ([CourtId])       REFERENCES [Courts]([Id])       ON DELETE SET NULL,
        CONSTRAINT [FK_SupremeCourt_LegalMembers] FOREIGN KEY ([LegalMemberId]) REFERENCES [LegalMembers]([Id]) ON DELETE NO ACTION
    );
    CREATE INDEX [IX_SupremeCourtCases_BranchId] ON [SupremeCourtCases]([BranchId]);
    CREATE INDEX [IX_SupremeCourtCases_Status]   ON [SupremeCourtCases]([Status]);
    PRINT 'Created: SupremeCourtCases';
END
ELSE PRINT 'Already exists: SupremeCourtCases';
");

            migrationBuilder.Sql(@"
-- ═══════════════════════════════════════════════════
-- 3. تسوية الحجوزات
-- ═══════════════════════════════════════════════════
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'ReservationSettlements')
BEGIN
    CREATE TABLE [ReservationSettlements] (
        [Id]                    uniqueidentifier NOT NULL DEFAULT NEWID(),
        [IncidentNumber]        nvarchar(200)    NOT NULL,
        [ReserveeName]          nvarchar(300)    NOT NULL DEFAULT N'',
        [ReservationSource]     nvarchar(300)    NULL,
        [ReservationDate]       datetime2        NOT NULL DEFAULT GETDATE(),
        [SettlementDate]        datetime2        NULL,
        [BranchId]              uniqueidentifier NULL,
        [LegalMemberId]         uniqueidentifier NULL,
        [ReservationAmount]     decimal(18,3)    NULL,
        [SettledAmount]         decimal(18,3)    NULL,
        [Status]                nvarchar(50)     NOT NULL DEFAULT N'قيد المعالجة',
        [CourtOrderNumber]      nvarchar(200)    NULL,
        [Notes]                 nvarchar(max)    NULL,
        [Created]               datetime2        NOT NULL DEFAULT GETUTCDATE(),
        [Modified]              datetime2        NULL,
        CONSTRAINT [PK_ReservationSettlements] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ReservationSettlements_Branches]     FOREIGN KEY ([BranchId])      REFERENCES [Branches]([Id])     ON DELETE SET NULL,
        CONSTRAINT [FK_ReservationSettlements_LegalMembers] FOREIGN KEY ([LegalMemberId]) REFERENCES [LegalMembers]([Id]) ON DELETE NO ACTION
    );
    CREATE INDEX [IX_ReservationSettlements_BranchId] ON [ReservationSettlements]([BranchId]);
    CREATE INDEX [IX_ReservationSettlements_Status]   ON [ReservationSettlements]([Status]);
    PRINT 'Created: ReservationSettlements';
END
ELSE PRINT 'Already exists: ReservationSettlements';
");

            migrationBuilder.Sql(@"
-- ═══════════════════════════════════════════════════
-- 4. تسوية أتعاب إدارة القضايا
-- ═══════════════════════════════════════════════════
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'CaseManagementFees')
BEGIN
    CREATE TABLE [CaseManagementFees] (
        [Id]                    uniqueidentifier NOT NULL DEFAULT NEWID(),
        [IncidentNumber]        nvarchar(200)    NOT NULL,
        [LawyerName]            nvarchar(300)    NOT NULL DEFAULT N'',
        [ContractNumber]        nvarchar(200)    NULL,
        [FeeDate]               datetime2        NOT NULL DEFAULT GETDATE(),
        [PaymentDate]           datetime2        NULL,
        [BranchId]              uniqueidentifier NULL,
        [LegalMemberId]         uniqueidentifier NULL,
        [TotalFees]             decimal(18,3)    NOT NULL DEFAULT 0,
        [PaidAmount]            decimal(18,3)    NOT NULL DEFAULT 0,
        [PaymentStatus]         nvarchar(50)     NOT NULL DEFAULT N'غير مسدد',
        [PaymentMethod]         nvarchar(100)    NULL,
        [Notes]                 nvarchar(max)    NULL,
        [Created]               datetime2        NOT NULL DEFAULT GETUTCDATE(),
        [Modified]              datetime2        NULL,
        CONSTRAINT [PK_CaseManagementFees] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CaseManagementFees_Branches]     FOREIGN KEY ([BranchId])      REFERENCES [Branches]([Id])     ON DELETE SET NULL,
        CONSTRAINT [FK_CaseManagementFees_LegalMembers] FOREIGN KEY ([LegalMemberId]) REFERENCES [LegalMembers]([Id]) ON DELETE NO ACTION
    );
    CREATE INDEX [IX_CaseManagementFees_BranchId]     ON [CaseManagementFees]([BranchId]);
    CREATE INDEX [IX_CaseManagementFees_PaymentStatus] ON [CaseManagementFees]([PaymentStatus]);
    PRINT 'Created: CaseManagementFees';
END
ELSE PRINT 'Already exists: CaseManagementFees';
");

            migrationBuilder.Sql(@"
-- تسجيل الـ migration
IF NOT EXISTS (SELECT 1 FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20260609000020_AddCasesAndSettlements')
BEGIN
    INSERT INTO [__EFMigrationsHistory] VALUES (N'20260609000020_AddCasesAndSettlements', N'9.0.0');
    PRINT 'Migration registered.';
END
");

            migrationBuilder.Sql(@"
PRINT '=== تم إنشاء جداول القضايا والتسويات بنجاح ===';
");

            // ═══════════ 5/17: PrivateLawyerFees.sql ═══════════
            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'PrivateLawyerFees')
BEGIN
    CREATE TABLE [PrivateLawyerFees] (
        [Id]               uniqueidentifier NOT NULL DEFAULT NEWID(),
        [IncidentNumber]   nvarchar(200)    NOT NULL,
        [PrivateLawyerId]  uniqueidentifier NULL,
        [ContractNumber]   nvarchar(200)    NULL,
        [FeeDate]          datetime2        NOT NULL DEFAULT GETDATE(),
        [PaymentDate]      datetime2        NULL,
        [BranchId]         uniqueidentifier NULL,
        [LegalMemberId]    uniqueidentifier NULL,
        [TotalFees]        decimal(18,3)    NOT NULL DEFAULT 0,
        [PaidAmount]       decimal(18,3)    NOT NULL DEFAULT 0,
        [PaymentStatus]    nvarchar(50)     NOT NULL DEFAULT N'غير مسدد',
        [PaymentMethod]    nvarchar(100)    NULL,
        [Notes]            nvarchar(max)    NULL,
        [Created]          datetime2        NOT NULL DEFAULT GETUTCDATE(),
        [Modified]         datetime2        NULL,
        CONSTRAINT [PK_PrivateLawyerFees] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PrivateLawyerFees_PrivateLawyers] FOREIGN KEY ([PrivateLawyerId]) REFERENCES [PrivateLawyers]([Id]) ON DELETE SET NULL,
        CONSTRAINT [FK_PrivateLawyerFees_Branches]       FOREIGN KEY ([BranchId])        REFERENCES [Branches]([Id])       ON DELETE SET NULL,
        CONSTRAINT [FK_PrivateLawyerFees_LegalMembers]   FOREIGN KEY ([LegalMemberId])   REFERENCES [LegalMembers]([Id])   ON DELETE NO ACTION
    );
    CREATE INDEX [IX_PrivateLawyerFees_PrivateLawyerId] ON [PrivateLawyerFees]([PrivateLawyerId]);
    CREATE INDEX [IX_PrivateLawyerFees_BranchId]        ON [PrivateLawyerFees]([BranchId]);
    CREATE INDEX [IX_PrivateLawyerFees_PaymentStatus]   ON [PrivateLawyerFees]([PaymentStatus]);
    PRINT 'Created: PrivateLawyerFees';
END
ELSE PRINT 'Already exists: PrivateLawyerFees';
");

            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20260609000030_AddPrivateLawyerFees')
BEGIN
    INSERT INTO [__EFMigrationsHistory] VALUES (N'20260609000030_AddPrivateLawyerFees', N'9.0.0');
    PRINT 'Migration registered.';
END
");

            migrationBuilder.Sql(@"
PRINT '=== تم إنشاء جدول PrivateLawyerFees بنجاح ===';
");

            // ═══════════ 6/17: UpdateCaseManagementFees.sql ═══════════
            migrationBuilder.Sql(@"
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
");

            // ═══════════ 7/17: UpdatePrivateLawyerFees.sql ═══════════
            migrationBuilder.Sql(@"
-- رقم الملف
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('PrivateLawyerFees') AND name='FileNumber')
    ALTER TABLE [PrivateLawyerFees] ADD [FileNumber] nvarchar(200) NULL;

-- الدائرة (FK إلى Courts)
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('PrivateLawyerFees') AND name='CourtId')
BEGIN
    ALTER TABLE [PrivateLawyerFees] ADD [CourtId] uniqueidentifier NULL;
    ALTER TABLE [PrivateLawyerFees] ADD CONSTRAINT [FK_PrivateLawyerFees_Courts]
        FOREIGN KEY ([CourtId]) REFERENCES [Courts]([Id]) ON DELETE SET NULL;
END

-- حالة الملف: تحت التداول / مواجل / محكوم / مغلق
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('PrivateLawyerFees') AND name='FileStatus')
    ALTER TABLE [PrivateLawyerFees] ADD [FileStatus] nvarchar(100) NULL;

-- نوع الحكم: لصالح الشركة / ضد الشركة / تسوية
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('PrivateLawyerFees') AND name='VerdictType')
    ALTER TABLE [PrivateLawyerFees] ADD [VerdictType] nvarchar(100) NULL;

-- قيمة الحكم
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('PrivateLawyerFees') AND name='JudgmentAmount')
    ALTER TABLE [PrivateLawyerFees] ADD [JudgmentAmount] decimal(18,3) NULL;
");

            migrationBuilder.Sql(@"
PRINT '=== تم تحديث جدول PrivateLawyerFees بنجاح ===';
");

            // ═══════════ 8/17: UpdateTreasury.sql ═══════════
            migrationBuilder.Sql(@"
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
");

            // ═══════════ 9/17: AddPrivateLawyerCases.sql ═══════════
            migrationBuilder.Sql(@"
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
");

            // ═══════════ 10/17: AddCourtPermissions.sql ═══════════
            migrationBuilder.Sql(@"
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
");

            // ═══════════ 11/17: ApplyNewColumns.sql ═══════════
            migrationBuilder.Sql(@"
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
");

            migrationBuilder.Sql(@"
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
");

            migrationBuilder.Sql(@"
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
");

            migrationBuilder.Sql(@"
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
");

            migrationBuilder.Sql(@"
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
");

            migrationBuilder.Sql(@"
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
");

            migrationBuilder.Sql(@"
PRINT '';
PRINT '=== اكتملت جميع التغييرات بنجاح ===';
");

            // ═══════════ 12/17: CreateAllMissingTables.sql ═══════════
            migrationBuilder.Sql(@"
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
");

            migrationBuilder.Sql(@"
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
");

            migrationBuilder.Sql(@"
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
");

            migrationBuilder.Sql(@"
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
");

            migrationBuilder.Sql(@"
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
");

            migrationBuilder.Sql(@"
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
");

            migrationBuilder.Sql(@"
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
");

            migrationBuilder.Sql(@"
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
");

            migrationBuilder.Sql(@"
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
");

            migrationBuilder.Sql(@"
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
");

            migrationBuilder.Sql(@"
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
");

            migrationBuilder.Sql(@"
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
");

            migrationBuilder.Sql(@"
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
");

            migrationBuilder.Sql(@"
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
");

            migrationBuilder.Sql(@"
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
");

            migrationBuilder.Sql(@"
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
");

            migrationBuilder.Sql(@"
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
");

            migrationBuilder.Sql(@"
-- ══════════════════════════════════════════════════════════════
-- 16. تسجيل Migration في EF History
-- ══════════════════════════════════════════════════════════════
IF NOT EXISTS (SELECT 1 FROM [__EFMigrationsHistory] WHERE MigrationId='20260611000001_AddLegalMemberAndSubCourtToLawsuit')
    INSERT INTO [__EFMigrationsHistory] VALUES ('20260611000001_AddLegalMemberAndSubCourtToLawsuit','9.0.10');

IF NOT EXISTS (SELECT 1 FROM [__EFMigrationsHistory] WHERE MigrationId='20260611000002_CreateAllMissingTables')
    INSERT INTO [__EFMigrationsHistory] VALUES ('20260611000002_CreateAllMissingTables','9.0.10');
");

            migrationBuilder.Sql(@"
PRINT '';
PRINT '=== اكتمل تنفيذ السكريبت بنجاح ===';
");

            // ═══════════ 13/17: AddMailParties.sql ═══════════
            migrationBuilder.Sql(@"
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
");

            migrationBuilder.Sql(@"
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
");

            migrationBuilder.Sql(@"
-- 3. SendingPartyId على MailRecords
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('MailRecords') AND name='SendingPartyId')
BEGIN
    ALTER TABLE MailRecords ADD SendingPartyId UNIQUEIDENTIFIER NULL;
    ALTER TABLE MailRecords ADD CONSTRAINT FK_MR_SendingParty
        FOREIGN KEY (SendingPartyId) REFERENCES SendingParties(Id) ON DELETE SET NULL;
    PRINT '✓ SendingPartyId → MailRecords';
END ELSE PRINT '← SendingPartyId في MailRecords موجود';
");

            migrationBuilder.Sql(@"
-- 4. ReceivingPartyId على MailRecords
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('MailRecords') AND name='ReceivingPartyId')
BEGIN
    ALTER TABLE MailRecords ADD ReceivingPartyId UNIQUEIDENTIFIER NULL;
    ALTER TABLE MailRecords ADD CONSTRAINT FK_MR_ReceivingParty
        FOREIGN KEY (ReceivingPartyId) REFERENCES ReceivingParties(Id) ON DELETE SET NULL;
    PRINT '✓ ReceivingPartyId → MailRecords';
END ELSE PRINT '← ReceivingPartyId في MailRecords موجود';
");

            migrationBuilder.Sql(@"
-- 5. تسجيل في EF Migration History
IF NOT EXISTS (SELECT 1 FROM [__EFMigrationsHistory] WHERE MigrationId='20260611000003_AddMailParties')
    INSERT INTO [__EFMigrationsHistory] VALUES ('20260611000003_AddMailParties','9.0.10');
");

            migrationBuilder.Sql(@"
PRINT '=== اكتمل التنفيذ ===';
");

            // ═══════════ 14/17: AddPlaintiffDefendantFK.sql ═══════════
            migrationBuilder.Sql(@"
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
");

            migrationBuilder.Sql(@"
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
");

            migrationBuilder.Sql(@"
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
");

            migrationBuilder.Sql(@"
-- تسجيل Migration
IF NOT EXISTS (SELECT 1 FROM [__EFMigrationsHistory] WHERE MigrationId='20260611000004_AddPlaintiffDefendantFK')
    INSERT INTO [__EFMigrationsHistory] VALUES ('20260611000004_AddPlaintiffDefendantFK','9.0.10');
");

            migrationBuilder.Sql(@"
PRINT '=== اكتمل التنفيذ ===';
");

            // ═══════════ 15/17: AddPlaintiffFK_AppealSupreme.sql ═══════════
            migrationBuilder.Sql(@"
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
");

            migrationBuilder.Sql(@"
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
");

            migrationBuilder.Sql(@"
PRINT '=== اكتمل التنفيذ ===';
");

            // ═══════════ 16/17: AddPrivateLawyerFK_Supreme.sql ═══════════
            migrationBuilder.Sql(@"
-- =====================================================
-- AddPrivateLawyerFK_Supreme.sql
-- يضيف عمود PrivateLawyerId إلى جدول SupremeCourtCases
-- شغّل هذا الملف في SSMS مرة واحدة فقط
-- =====================================================

-- 1) إضافة عمود PrivateLawyerId
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'SupremeCourtCases')
      AND name = N'PrivateLawyerId'
)
BEGIN
    ALTER TABLE SupremeCourtCases
        ADD PrivateLawyerId UNIQUEIDENTIFIER NULL;

    ALTER TABLE SupremeCourtCases
        ADD CONSTRAINT FK_SupremeCourtCases_PrivateLawyer
        FOREIGN KEY (PrivateLawyerId)
        REFERENCES PrivateLawyers(Id)
        ON DELETE SET NULL;

    PRINT 'تم إضافة عمود PrivateLawyerId بنجاح.';
END
ELSE
BEGIN
    PRINT 'العمود PrivateLawyerId موجود مسبقاً.';
END
");

            // ═══════════ 17/17: AddVerdictType_Supreme.sql ═══════════
            migrationBuilder.Sql(@"
-- =====================================================
-- AddVerdictType_Supreme.sql
-- يضيف عمود VerdictType إلى جدول SupremeCourtCases
-- شغّل في SSMS مرة واحدة فقط
-- =====================================================

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'SupremeCourtCases')
      AND name = N'VerdictType'
)
BEGIN
    ALTER TABLE SupremeCourtCases
        ADD VerdictType NVARCHAR(50) NULL;
    PRINT 'تم إضافة عمود VerdictType بنجاح.';
END
ELSE
BEGIN
    PRINT 'العمود VerdictType موجود مسبقاً.';
END
");

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // لا يوجد تراجع تلقائي لهذا الـ migration (سكربتات يدوية مجمّعة).
        }
    }
}