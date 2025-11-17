using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mogaERP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addTaskResult : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FileResultName",
                schema: "HR",
                table: "TaskManagements",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileResultPath",
                schema: "HR",
                table: "TaskManagements",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TextResult",
                schema: "HR",
                table: "TaskManagements",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FileResultName",
                schema: "HR",
                table: "TaskManagements");

            migrationBuilder.DropColumn(
                name: "FileResultPath",
                schema: "HR",
                table: "TaskManagements");

            migrationBuilder.DropColumn(
                name: "TextResult",
                schema: "HR",
                table: "TaskManagements");
        }
    }
}
