using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Orbit.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddIsAppliedToJobPostings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsApplied",
                table: "JobPostings",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsApplied",
                table: "JobPostings");
        }
    }
}
