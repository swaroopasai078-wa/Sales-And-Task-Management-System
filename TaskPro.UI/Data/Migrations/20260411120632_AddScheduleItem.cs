using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskPro.UI.Migrations
{
    /// <inheritdoc />
    public partial class AddScheduleItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Schedules",
                table: "Schedules");

            migrationBuilder.RenameTable(
                name: "Schedules",
                newName: "ScheduleItem");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Sales",
                newName: "UserId");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "ScheduleItem",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "ScheduleItem",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ScheduleItem",
                table: "ScheduleItem",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ScheduleItem",
                table: "ScheduleItem");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "ScheduleItem");

            migrationBuilder.RenameTable(
                name: "ScheduleItem",
                newName: "Schedules");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "Sales",
                newName: "Description");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Schedules",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Schedules",
                table: "Schedules",
                column: "Id");
        }
    }
}
