using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskPro.UI.Migrations
{
    /// <inheritdoc />
    public partial class AddScheduler : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Sales",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Email",
                table: "Sales");
        }
    }
}
