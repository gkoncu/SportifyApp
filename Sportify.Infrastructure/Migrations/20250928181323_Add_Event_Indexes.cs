using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sportify.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Add_Event_Indexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Events_ClassId_StartAt",
                table: "Events",
                columns: new[] { "ClassId", "StartAt" })
                .Annotation("SqlServer:Include", new[] { "Type", "IsMandatory", "Title" });

            migrationBuilder.CreateIndex(
                name: "IX_Events_StartAt",
                table: "Events",
                column: "StartAt");

            migrationBuilder.CreateIndex(
                name: "IX_EventAttendances_EventId",
                table: "EventAttendances",
                column: "EventId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Events_ClassId_StartAt",
                table: "Events");

            migrationBuilder.DropIndex(
                name: "IX_Events_StartAt",
                table: "Events");

            migrationBuilder.DropIndex(
                name: "IX_EventAttendances_EventId",
                table: "EventAttendances");
        }
    }
}
