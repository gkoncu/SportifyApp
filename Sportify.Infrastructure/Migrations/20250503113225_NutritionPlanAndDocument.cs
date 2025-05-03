using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sportify.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class NutritionPlanAndDocument : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FileName",
                table: "NutritionPlans",
                newName: "FilePath");

            migrationBuilder.AddColumn<string>(
                name: "FilePath",
                table: "Documents",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FilePath",
                table: "Documents");

            migrationBuilder.RenameColumn(
                name: "FilePath",
                table: "NutritionPlans",
                newName: "FileName");
        }
    }
}
