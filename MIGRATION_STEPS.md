# خطوات إكمال تحويل سكربتات SQL إلى Migrations

## شن اللي تم

كل سكربتات SQL اليدوية (17 ملف) اتجمعت في migration واحد:

```
LegalDepatment/Migrations/20260611120000_ConvertSqlScriptsToMigrations.cs
```

كل أوامره **idempotent** (محمية بـ `IF NOT EXISTS`) — يعني آمن يتنفذ على LegalDB1 الحالية (ما يعيدش إنشاء الموجود) وعلى أي قاعدة جديدة (يبنيها كاملة).

السكربتات الأصلية اتنقلت إلى مجلد `_SqlArchive/` كمرجع.

كذلك اتنقلت 5 ملفات migrations قديمة إلى `_SqlArchive/OldCsMigrations/` — هذي كانت مكتوبة يدوياً **بدون** `[Migration]` attribute فـ EF ما كانش يشوفها أصلاً (لهذا كنتي مضطرة تنزلي كل شيء يدوي بـ SSMS). محتواها موجود بالكامل داخل الـ migration الجديد عبر ApplyMigrations.sql و ApplyNewColumns.sql.

## الخطوات الباقية (على جهازك)

### 1) تأكدي أن InitialCreate مسجّل في القاعدة

في SSMS على LegalDB1:

```sql
SELECT * FROM __EFMigrationsHistory WHERE MigrationId = '20260608154143_InitialCreate';
```

إذا ما رجعش صف، نفّذي:

```sql
INSERT INTO __EFMigrationsHistory (MigrationId, ProductVersion)
VALUES ('20260608154143_InitialCreate', '9.0.10');
```

### 2) زامني الـ ModelSnapshot

الـ Snapshot الحالي ناقصه حوالي 25 entity (Treasury, AppealCase, PrivateLawyerFee...). في Package Manager Console بداخل Visual Studio:

```powershell
Add-Migration SyncModelSnapshot
```

بعدها **افتحي الملف المتولد `*_SyncModelSnapshot.cs` وامسحي كل محتوى `Up()` و `Down()`** (خليهم فاضيين). هذا مقصود: الجداول موجودة فعلاً، الهدف فقط تحديث الـ Snapshot باش الـ migrations الجاية تتولد صح.

(أو قوليلي بعد ما تنفذي Add-Migration ونمسحهم أنا.)

### 3) نزّلي على القاعدة

```powershell
Update-Database
```

هذا يسجل الـ migrations الجديدة في `__EFMigrationsHistory` — وكل الأوامر على القاعدة الحالية بتكون no-op لأن كل شيء موجود.

## من هنا وطالع

أي تعديل جديد على الـ Models:

```powershell
Add-Migration اسم_التعديل
Update-Database
```

بدون سكربتات يدوية نهائياً.
