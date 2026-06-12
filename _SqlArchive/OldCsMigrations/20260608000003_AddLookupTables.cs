using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LegalDepatment.Migrations
{
    /// <inheritdoc />
    public partial class AddLookupTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LegalDivisions",
                columns: table => new
                {
                    Id      = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    DivisionName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Created  = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Modified = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table => table.PrimaryKey("PK_LegalDivisions", x => x.Id));

            migrationBuilder.CreateTable(
                name: "Banks",
                columns: table => new
                {
                    Id      = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    BankName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Created  = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Modified = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table => table.PrimaryKey("PK_Banks", x => x.Id));

            migrationBuilder.CreateTable(
                name: "Defendants",
                columns: table => new
                {
                    Id      = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    DefendantName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Created  = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Modified = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table => table.PrimaryKey("PK_Defendants", x => x.Id));

            migrationBuilder.CreateTable(
                name: "LegalMembers",
                columns: table => new
                {
                    Id      = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    MemberName     = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Specialization = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Created  = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Modified = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table => table.PrimaryKey("PK_LegalMembers", x => x.Id));

            migrationBuilder.CreateTable(
                name: "PrivateLawyers",
                columns: table => new
                {
                    Id      = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    LawyerName     = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Phone          = table.Column<string>(type: "nvarchar(50)",  maxLength: 50,  nullable: true),
                    Specialization = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LicenseNumber  = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Notes          = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Created  = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Modified = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table => table.PrimaryKey("PK_PrivateLawyers", x => x.Id));

            migrationBuilder.CreateTable(
                name: "StaffRoles",
                columns: table => new
                {
                    Id      = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    RoleName    = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Created  = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Modified = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table => table.PrimaryKey("PK_StaffRoles", x => x.Id));

            migrationBuilder.CreateTable(
                name: "Treasuries",
                columns: table => new
                {
                    Id      = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    TransactionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TransactionType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description     = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Amount    = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    Reference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Notes     = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Created  = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Modified = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table => table.PrimaryKey("PK_Treasuries", x => x.Id));

            migrationBuilder.CreateTable(
                name: "Consultations",
                columns: table => new
                {
                    Id      = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    RequestDate     = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RequestingParty = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Subject     = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Status      = table.Column<string>(type: "nvarchar(50)",  maxLength: 50,  nullable: false),
                    AssignedTo  = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ResponseDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Response    = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Notes       = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Created  = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Modified = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table => table.PrimaryKey("PK_Consultations", x => x.Id));

            migrationBuilder.CreateTable(
                name: "DocumentRecords",
                columns: table => new
                {
                    Id      = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    DocumentNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DocumentDate   = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Title          = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    DocumentType   = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IssuingAuthority = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Notes    = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Created  = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Modified = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table => table.PrimaryKey("PK_DocumentRecords", x => x.Id));

            migrationBuilder.CreateTable(
                name: "MailRecords",
                columns: table => new
                {
                    Id      = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    MailNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MailDate   = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Direction  = table.Column<string>(type: "nvarchar(20)",  maxLength: 20,  nullable: false),
                    Subject    = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    FromTo     = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    HandledBy  = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Notes    = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Created  = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Modified = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table => table.PrimaryKey("PK_MailRecords", x => x.Id));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "LegalDivisions");
            migrationBuilder.DropTable(name: "Banks");
            migrationBuilder.DropTable(name: "Defendants");
            migrationBuilder.DropTable(name: "LegalMembers");
            migrationBuilder.DropTable(name: "PrivateLawyers");
            migrationBuilder.DropTable(name: "StaffRoles");
            migrationBuilder.DropTable(name: "Treasuries");
            migrationBuilder.DropTable(name: "Consultations");
            migrationBuilder.DropTable(name: "DocumentRecords");
            migrationBuilder.DropTable(name: "MailRecords");
        }
    }
}
