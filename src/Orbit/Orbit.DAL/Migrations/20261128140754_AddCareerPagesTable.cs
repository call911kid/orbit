using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Orbit.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddCareerPagesTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CareerPages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Url = table.Column<string>(type: "nvarchar(850)", maxLength: 850, nullable: false),
                    LastVisitedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CareerPages", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CareerPages_LastVisitedAt",
                table: "CareerPages",
                column: "LastVisitedAt");

            migrationBuilder.CreateIndex(
                name: "IX_CareerPages_Url",
                table: "CareerPages",
                column: "Url",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CareerPages");
        }
    }
}
