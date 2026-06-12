using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LegalDepatment.Migrations
{
    public partial class AddLawsuit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Lawsuits",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    IncidentNumber    = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CaseNumber        = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RegistrationDate  = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CaseYear          = table.Column<int>(type: "int", nullable: false),
                    PlaintiffId       = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LawyerId          = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    BranchId          = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CourtId           = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ConcernedEntityId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CaseType          = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CourtLevel        = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Status            = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, defaultValue: "نشطة"),
                    ClaimAmount       = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    JudgmentAmount    = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    NextHearingDate   = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastHearingResult = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Notes             = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Created           = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    Modified          = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lawsuits", x => x.Id);
                    table.ForeignKey("FK_Lawsuits_Plaintiffs",      x => x.PlaintiffId,       "Plaintiffs",      "Id", onDelete: ReferentialAction.SetNull);
                    table.ForeignKey("FK_Lawsuits_Lawyers",         x => x.LawyerId,          "Lawyers",         "Id", onDelete: ReferentialAction.SetNull);
                    table.ForeignKey("FK_Lawsuits_Branches",        x => x.BranchId,          "Branches",        "Id", onDelete: ReferentialAction.SetNull);
                    table.ForeignKey("FK_Lawsuits_Courts",          x => x.CourtId,           "Courts",          "Id", onDelete: ReferentialAction.SetNull);
                    table.ForeignKey("FK_Lawsuits_ConcernedEntities", x => x.ConcernedEntityId, "ConcernedEntities", "Id", onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex("IX_Lawsuits_BranchId",          "Lawsuits", "BranchId");
            migrationBuilder.CreateIndex("IX_Lawsuits_PlaintiffId",        "Lawsuits", "PlaintiffId");
            migrationBuilder.CreateIndex("IX_Lawsuits_LawyerId",           "Lawsuits", "LawyerId");
            migrationBuilder.CreateIndex("IX_Lawsuits_CourtId",            "Lawsuits", "CourtId");
            migrationBuilder.CreateIndex("IX_Lawsuits_ConcernedEntityId",  "Lawsuits", "ConcernedEntityId");
            migrationBuilder.CreateIndex("IX_Lawsuits_Status",             "Lawsuits", "Status");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "Lawsuits");
        }
    }
}
