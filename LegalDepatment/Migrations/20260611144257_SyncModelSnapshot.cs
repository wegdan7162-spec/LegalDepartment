using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LegalDepatment.Migrations
{
    /// <summary>
    /// Migration فارغ مقصود: هدفه الوحيد تحديث ApplicationDbContextModelSnapshot
    /// ليطابق الموديل الحالي. الجداول والأعمدة موجودة فعلاً في القاعدة
    /// (أنشأها 20260611120000_ConvertSqlScriptsToMigrations أو سكربتات SSMS القديمة).
    /// لا تضيفي أي أوامر هنا.
    /// </summary>
    public partial class SyncModelSnapshot : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // فارغ مقصود — مزامنة Snapshot فقط
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // فارغ مقصود
        }
    }
}
