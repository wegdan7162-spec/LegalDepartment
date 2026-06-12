using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LegalDepatment.Migrations
{
    public partial class AddLegalMemberAndSubCourtToLawsuit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ── إضافة CourtId لجدول LegalDivisions ────────────────
            migrationBuilder.AddColumn<Guid>(
                name: "CourtId",
                table: "LegalDivisions",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LegalDivisions_CourtId",
                table: "LegalDivisions",
                column: "CourtId");

            migrationBuilder.AddForeignKey(
                name: "FK_LegalDivisions_Courts_CourtId",
                table: "LegalDivisions",
                column: "CourtId",
                principalTable: "Courts",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            // ── إضافة LegalMemberId لجدول Lawsuits ────────────────
            migrationBuilder.AddColumn<Guid>(
                name: "LegalMemberId",
                table: "Lawsuits",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Lawsuits_LegalMemberId",
                table: "Lawsuits",
                column: "LegalMemberId");

            migrationBuilder.AddForeignKey(
                name: "FK_Lawsuits_LegalMembers_LegalMemberId",
                table: "Lawsuits",
                column: "LegalMemberId",
                principalTable: "LegalMembers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            // ── إضافة LegalDivisionId لجدول Lawsuits ──────────────
            migrationBuilder.AddColumn<Guid>(
                name: "LegalDivisionId",
                table: "Lawsuits",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Lawsuits_LegalDivisionId",
                table: "Lawsuits",
                column: "LegalDivisionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Lawsuits_LegalDivisions_LegalDivisionId",
                table: "Lawsuits",
                column: "LegalDivisionId",
                principalTable: "LegalDivisions",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(name: "FK_LegalDivisions_Courts_CourtId",              table: "LegalDivisions");
            migrationBuilder.DropForeignKey(name: "FK_Lawsuits_LegalMembers_LegalMemberId",        table: "Lawsuits");
            migrationBuilder.DropForeignKey(name: "FK_Lawsuits_LegalDivisions_LegalDivisionId",    table: "Lawsuits");

            migrationBuilder.DropIndex(name: "IX_LegalDivisions_CourtId",     table: "LegalDivisions");
            migrationBuilder.DropIndex(name: "IX_Lawsuits_LegalMemberId",     table: "Lawsuits");
            migrationBuilder.DropIndex(name: "IX_Lawsuits_LegalDivisionId",   table: "Lawsuits");

            migrationBuilder.DropColumn(name: "CourtId",         table: "LegalDivisions");
            migrationBuilder.DropColumn(name: "LegalMemberId",   table: "Lawsuits");
            migrationBuilder.DropColumn(name: "LegalDivisionId", table: "Lawsuits");
        }
    }
}
