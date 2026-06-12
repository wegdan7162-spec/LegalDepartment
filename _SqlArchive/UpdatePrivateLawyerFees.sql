-- =====================================================
-- تحديث جدول PrivateLawyerFees - إضافة حقول الملف والدائرة والحكم
-- شغّله في SSMS على قاعدة LegalDB1
-- =====================================================
USE [LegalDB1];
GO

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

GO
PRINT '=== تم تحديث جدول PrivateLawyerFees بنجاح ===';
