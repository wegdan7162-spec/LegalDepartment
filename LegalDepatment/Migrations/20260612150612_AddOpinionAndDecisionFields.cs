using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LegalDepatment.Migrations
{
    /// <inheritdoc />
    public partial class AddOpinionAndDecisionFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "LegalMemberId",
                table: "LegalDecisions",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "LegalDecisions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LegalDecisions_LegalMemberId",
                table: "LegalDecisions",
                column: "LegalMemberId");

            migrationBuilder.AddForeignKey(
                name: "FK_LegalDecisions_LegalMembers_LegalMemberId",
                table: "LegalDecisions",
                column: "LegalMemberId",
                principalTable: "LegalMembers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LegalDecisions_LegalMembers_LegalMemberId",
                table: "LegalDecisions");

            migrationBuilder.DropIndex(
                name: "IX_LegalDecisions_LegalMemberId",
                table: "LegalDecisions");

            migrationBuilder.DropColumn(
                name: "LegalMemberId",
                table: "LegalDecisions");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "LegalDecisions");
        }
    }
}
