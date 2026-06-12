using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LegalDepatment.Migrations
{
    public partial class AddLegalMemberExpansionAndSessions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // توسعة جدول LegalMembers
            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                table: "LegalMembers",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "LegalMembers",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CasesWon",
                table: "LegalMembers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CasesLost",
                table: "LegalMembers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_LegalMembers_AspNetUsers_UserId",
                table: "LegalMembers",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            // جدول الدوائر القضائية
            migrationBuilder.CreateTable(
                name: "MemberCourtDivisions",
                columns: table => new
                {
                    Id            = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    DivisionName  = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    LegalMemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Created       = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Modified      = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MemberCourtDivisions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MemberCourtDivisions_LegalMembers_LegalMemberId",
                        column: x => x.LegalMemberId,
                        principalTable: "LegalMembers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MemberCourtDivisions_LegalMemberId",
                table: "MemberCourtDivisions",
                column: "LegalMemberId");

            // جدول يومية الجلسات
            migrationBuilder.CreateTable(
                name: "SessionAttendances",
                columns: table => new
                {
                    Id            = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    SessionDate   = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SessionType   = table.Column<int>(type: "int", nullable: false),
                    Notes         = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CaseReference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LegalMemberId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Created       = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Modified      = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SessionAttendances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SessionAttendances_LegalMembers_LegalMemberId",
                        column: x => x.LegalMemberId,
                        principalTable: "LegalMembers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SessionAttendances_LegalMemberId",
                table: "SessionAttendances",
                column: "LegalMemberId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "SessionAttendances");
            migrationBuilder.DropTable(name: "MemberCourtDivisions");

            migrationBuilder.DropForeignKey(
                name: "FK_LegalMembers_AspNetUsers_UserId",
                table: "LegalMembers");

            migrationBuilder.DropColumn(name: "PhoneNumber",  table: "LegalMembers");
            migrationBuilder.DropColumn(name: "UserId",       table: "LegalMembers");
            migrationBuilder.DropColumn(name: "CasesWon",     table: "LegalMembers");
            migrationBuilder.DropColumn(name: "CasesLost",    table: "LegalMembers");
        }
    }
}
