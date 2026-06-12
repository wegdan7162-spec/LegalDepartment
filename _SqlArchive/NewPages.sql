-- =====================================================
-- جداول القضايا والتسويات الجديدة
-- شغّله في SSMS على قاعدة LegalDB1
-- =====================================================
USE [LegalDB1];
GO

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
GO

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
GO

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
GO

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
GO

-- تسجيل الـ migration
IF NOT EXISTS (SELECT 1 FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20260609000020_AddCasesAndSettlements')
BEGIN
    INSERT INTO [__EFMigrationsHistory] VALUES (N'20260609000020_AddCasesAndSettlements', N'9.0.0');
    PRINT 'Migration registered.';
END
GO

PRINT '=== تم إنشاء جداول القضايا والتسويات بنجاح ===';
