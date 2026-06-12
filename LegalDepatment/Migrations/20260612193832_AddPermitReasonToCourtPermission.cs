using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LegalDepatment.Migrations
{
    /// <inheritdoc />
    public partial class AddPermitReasonToCourtPermission : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PermitReason",
                table: "CourtPermissions",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ReasonDetails",
                table: "CourtPermissions",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PermitReason",
                table: "CourtPermissions");

            migrationBuilder.DropColumn(
                name: "ReasonDetails",
                table: "CourtPermissions");
        }
    }
}
