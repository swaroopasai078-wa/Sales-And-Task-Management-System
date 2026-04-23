using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskPro.UI.Migrations
{
    /// <inheritdoc />
    public partial class Tasks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ScheduleItem",
                table: "ScheduleItem");

            migrationBuilder.RenameTable(
                name: "ScheduleItem",
                newName: "ScheduleItems");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ScheduleItems",
                table: "ScheduleItems",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ScheduleItems",
                table: "ScheduleItems");

            migrationBuilder.RenameTable(
                name: "ScheduleItems",
                newName: "ScheduleItem");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ScheduleItem",
                table: "ScheduleItem",
                column: "Id");
        }
    }
}
