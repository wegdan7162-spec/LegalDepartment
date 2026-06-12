-- =====================================================
-- Script لتطبيق جميع الـ Migrations الناقصة على LegalDB1
-- شغّله في SSMS على قاعدة LegalDB1
-- =====================================================
USE [LegalDB1];
GO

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
GO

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
GO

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
GO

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
GO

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
GO

PRINT '=== اكتمل تطبيق جميع الـ Migrations ===';
