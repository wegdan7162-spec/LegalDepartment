using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LegalDepatment.Migrations
{
    /// <inheritdoc />
    public partial class AddPrivateLawyerCaseDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "BranchId",
                table: "PrivateLawyerCases",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Division",
                table: "PrivateLawyerCases",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "JudgmentDate",
                table: "PrivateLawyerCases",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LegalMemberId",
                table: "PrivateLawyerCases",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PlaintiffName",
                table: "PrivateLawyerCases",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PrivateLawyerCases_BranchId",
                table: "PrivateLawyerCases",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_PrivateLawyerCases_LegalMemberId",
                table: "PrivateLawyerCases",
                column: "LegalMemberId");

            migrationBuilder.AddForeignKey(
                name: "FK_PrivateLawyerCases_Branches_BranchId",
                table: "PrivateLawyerCases",
                column: "BranchId",
                principalTable: "Branches",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PrivateLawyerCases_LegalMembers_LegalMemberId",
                table: "PrivateLawyerCases",
                column: "LegalMemberId",
                principalTable: "LegalMembers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PrivateLawyerCases_Branches_BranchId",
                table: "PrivateLawyerCases");

            migrationBuilder.DropForeignKey(
                name: "FK_PrivateLawyerCases_LegalMembers_LegalMemberId",
                table: "PrivateLawyerCases");

            migrationBuilder.DropIndex(
                name: "IX_PrivateLawyerCases_BranchId",
                table: "PrivateLawyerCases");

            migrationBuilder.DropIndex(
                name: "IX_PrivateLawyerCases_LegalMemberId",
                table: "PrivateLawyerCases");

            migrationBuilder.DropColumn(
                name: "BranchId",
                table: "PrivateLawyerCases");

            migrationBuilder.DropColumn(
                name: "Division",
                table: "PrivateLawyerCases");

            migrationBuilder.DropColumn(
                name: "JudgmentDate",
                table: "PrivateLawyerCases");

            migrationBuilder.DropColumn(
                name: "LegalMemberId",
                table: "PrivateLawyerCases");

            migrationBuilder.DropColumn(
                name: "PlaintiffName",
                table: "PrivateLawyerCases");
        }
    }
}
