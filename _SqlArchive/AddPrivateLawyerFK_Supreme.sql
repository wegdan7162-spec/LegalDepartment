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
