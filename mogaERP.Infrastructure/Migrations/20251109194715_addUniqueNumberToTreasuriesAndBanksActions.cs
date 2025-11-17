using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mogaERP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addUniqueNumberToTreasuriesAndBanksActions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SupplyReceiptNumber",
                schema: "Accounting",
                table: "SupplyReceipts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DispensePermissionNumber",
                schema: "Accounting",
                table: "DispensePermissions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DebitNoticeNumber",
                schema: "Accounting",
                table: "DebitNotices",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "AdditionNoticeNumber",
                schema: "Accounting",
                table: "AdditionNotices",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SupplyReceiptNumber",
                schema: "Accounting",
                table: "SupplyReceipts");

            migrationBuilder.DropColumn(
                name: "DispensePermissionNumber",
                schema: "Accounting",
                table: "DispensePermissions");

            migrationBuilder.DropColumn(
                name: "DebitNoticeNumber",
                schema: "Accounting",
                table: "DebitNotices");

            migrationBuilder.DropColumn(
                name: "AdditionNoticeNumber",
                schema: "Accounting",
                table: "AdditionNotices");
        }
    }
}
