using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mogaERP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addTaskUsersAndResults : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TextResult",
                schema: "HR",
                table: "TaskManagements");

            migrationBuilder.AddColumn<string>(
                name: "ResultDates",
                schema: "HR",
                table: "TaskManagements",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResultUsers",
                schema: "HR",
                table: "TaskManagements",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TextResults",
                schema: "HR",
                table: "TaskManagements",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ResultDates",
                schema: "HR",
                table: "TaskManagements");

            migrationBuilder.DropColumn(
                name: "ResultUsers",
                schema: "HR",
                table: "TaskManagements");

            migrationBuilder.DropColumn(
                name: "TextResults",
                schema: "HR",
                table: "TaskManagements");

            migrationBuilder.AddColumn<string>(
                name: "TextResult",
                schema: "HR",
                table: "TaskManagements",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);
        }
    }
}
