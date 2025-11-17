using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mogaERP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addIsPostedInEntries : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsFromTransaction",
                schema: "Accounting",
                table: "DailyRestrictions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsPosted",
                schema: "Accounting",
                table: "DailyRestrictions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "PostedDate",
                schema: "Accounting",
                table: "DailyRestrictions",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsFromTransaction",
                schema: "Accounting",
                table: "DailyRestrictions");

            migrationBuilder.DropColumn(
                name: "IsPosted",
                schema: "Accounting",
                table: "DailyRestrictions");

            migrationBuilder.DropColumn(
                name: "PostedDate",
                schema: "Accounting",
                table: "DailyRestrictions");
        }
    }
}
