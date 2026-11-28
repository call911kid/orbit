using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Orbit.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddJobPostingDiscoveryOriginAndAgent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DiscoveredBy",
                table: "JobPostings",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DiscoveryOrigin",
                table: "JobPostings",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "System");

            migrationBuilder.CreateIndex(
                name: "IX_JobPostings_DiscoveredBy",
                table: "JobPostings",
                column: "DiscoveredBy");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_JobPostings_DiscoveredBy",
                table: "JobPostings");

            migrationBuilder.DropColumn(
                name: "DiscoveredBy",
                table: "JobPostings");

            migrationBuilder.DropColumn(
                name: "DiscoveryOrigin",
                table: "JobPostings");
        }
    }
}
