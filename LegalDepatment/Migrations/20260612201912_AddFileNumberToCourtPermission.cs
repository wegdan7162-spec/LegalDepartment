using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LegalDepatment.Migrations
{
    /// <inheritdoc />
    public partial class AddFileNumberToCourtPermission : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FileNumber",
                table: "CourtPermissions",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FileNumber",
                table: "CourtPermissions");
        }
    }
}
