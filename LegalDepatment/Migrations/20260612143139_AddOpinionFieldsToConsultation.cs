using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LegalDepatment.Migrations
{
    /// <inheritdoc />
    public partial class AddOpinionFieldsToConsultation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "BranchId",
                table: "Consultations",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DepartmentId",
                table: "Consultations",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LegalMemberId",
                table: "Consultations",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Consultations_BranchId",
                table: "Consultations",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_Consultations_DepartmentId",
                table: "Consultations",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Consultations_LegalMemberId",
                table: "Consultations",
                column: "LegalMemberId");

            migrationBuilder.AddForeignKey(
                name: "FK_Consultations_Branches_BranchId",
                table: "Consultations",
                column: "BranchId",
                principalTable: "Branches",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Consultations_Departments_DepartmentId",
                table: "Consultations",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Consultations_LegalMembers_LegalMemberId",
                table: "Consultations",
                column: "LegalMemberId",
                principalTable: "LegalMembers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Consultations_Branches_BranchId",
                table: "Consultations");

            migrationBuilder.DropForeignKey(
                name: "FK_Consultations_Departments_DepartmentId",
                table: "Consultations");

            migrationBuilder.DropForeignKey(
                name: "FK_Consultations_LegalMembers_LegalMemberId",
                table: "Consultations");

            migrationBuilder.DropIndex(
                name: "IX_Consultations_BranchId",
                table: "Consultations");

            migrationBuilder.DropIndex(
                name: "IX_Consultations_DepartmentId",
                table: "Consultations");

            migrationBuilder.DropIndex(
                name: "IX_Consultations_LegalMemberId",
                table: "Consultations");

            migrationBuilder.DropColumn(
                name: "BranchId",
                table: "Consultations");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "Consultations");

            migrationBuilder.DropColumn(
                name: "LegalMemberId",
                table: "Consultations");
        }
    }
}
