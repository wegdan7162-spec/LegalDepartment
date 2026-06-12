using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LegalDepatment.Migrations
{
    /// <inheritdoc />
    public partial class AddReservationSettlementFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "BankId",
                table: "ReservationSettlements",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CaseNature",
                table: "ReservationSettlements",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CheckNumber",
                table: "ReservationSettlements",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DepartmentId",
                table: "ReservationSettlements",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PrimaryCaseNumber",
                table: "ReservationSettlements",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RegistrationDate",
                table: "ReservationSettlements",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "LawsuitNatures",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NatureName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Modified = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LawsuitNatures", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ReservingParties",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PartyName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Modified = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReservingParties", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ReservationSettlements_BankId",
                table: "ReservationSettlements",
                column: "BankId");

            migrationBuilder.CreateIndex(
                name: "IX_ReservationSettlements_DepartmentId",
                table: "ReservationSettlements",
                column: "DepartmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_ReservationSettlements_Banks_BankId",
                table: "ReservationSettlements",
                column: "BankId",
                principalTable: "Banks",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ReservationSettlements_Departments_DepartmentId",
                table: "ReservationSettlements",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReservationSettlements_Banks_BankId",
                table: "ReservationSettlements");

            migrationBuilder.DropForeignKey(
                name: "FK_ReservationSettlements_Departments_DepartmentId",
                table: "ReservationSettlements");

            migrationBuilder.DropTable(
                name: "LawsuitNatures");

            migrationBuilder.DropTable(
                name: "ReservingParties");

            migrationBuilder.DropIndex(
                name: "IX_ReservationSettlements_BankId",
                table: "ReservationSettlements");

            migrationBuilder.DropIndex(
                name: "IX_ReservationSettlements_DepartmentId",
                table: "ReservationSettlements");

            migrationBuilder.DropColumn(
                name: "BankId",
                table: "ReservationSettlements");

            migrationBuilder.DropColumn(
                name: "CaseNature",
                table: "ReservationSettlements");

            migrationBuilder.DropColumn(
                name: "CheckNumber",
                table: "ReservationSettlements");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "ReservationSettlements");

            migrationBuilder.DropColumn(
                name: "PrimaryCaseNumber",
                table: "ReservationSettlements");

            migrationBuilder.DropColumn(
                name: "RegistrationDate",
                table: "ReservationSettlements");
        }
    }
}
