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
