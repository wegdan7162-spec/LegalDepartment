-- شغّل هذا في SSMS على قاعدة LegalDB1
USE [LegalDB1];
GO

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
GO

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
GO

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
GO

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
GO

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
GO

-- تسجيل الـ migration
IF NOT EXISTS (SELECT 1 FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20260609000003_AddNewModules')
BEGIN
    INSERT INTO [__EFMigrationsHistory] VALUES (N'20260609000003_AddNewModules', N'9.0.0');
    PRINT 'Migration registered';
END
GO

PRINT '=== تم إنشاء الجداول بنجاح ===';
