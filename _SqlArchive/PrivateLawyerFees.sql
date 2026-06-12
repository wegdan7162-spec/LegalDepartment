-- =====================================================
-- جدول تسوية أتعاب المحامين الخواص
-- شغّله في SSMS على قاعدة LegalDB1
-- =====================================================
USE [LegalDB1];
GO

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
GO

IF NOT EXISTS (SELECT 1 FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20260609000030_AddPrivateLawyerFees')
BEGIN
    INSERT INTO [__EFMigrationsHistory] VALUES (N'20260609000030_AddPrivateLawyerFees', N'9.0.0');
    PRINT 'Migration registered.';
END
GO

PRINT '=== تم إنشاء جدول PrivateLawyerFees بنجاح ===';
