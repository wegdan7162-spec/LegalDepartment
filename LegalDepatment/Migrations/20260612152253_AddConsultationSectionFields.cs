using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LegalDepatment.Migrations
{
    /// <inheritdoc />
    public partial class AddConsultationSectionFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "LegalMemberId",
                table: "Contracts",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_LegalMemberId",
                table: "Contracts",
                column: "LegalMemberId");

            migrationBuilder.AddForeignKey(
                name: "FK_Contracts_LegalMembers_LegalMemberId",
                table: "Contracts",
                column: "LegalMemberId",
                principalTable: "LegalMembers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Contracts_LegalMembers_LegalMemberId",
                table: "Contracts");

            migrationBuilder.DropIndex(
                name: "IX_Contracts_LegalMemberId",
                table: "Contracts");

            migrationBuilder.DropColumn(
                name: "LegalMemberId",
                table: "Contracts");
        }
    }
}
