using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mogaERP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addReturnsToInvoices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DailyRestrictionId",
                schema: "Sales",
                table: "SalesReturns",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InvoiceId1",
                schema: "Sales",
                table: "SalesReturns",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReceiptPermissionId",
                schema: "Sales",
                table: "SalesReturns",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "HasReturns",
                schema: "Sales",
                table: "SalesInvoices",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ReturnId",
                schema: "Sales",
                table: "SalesInvoices",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SalesReturns_DailyRestrictionId",
                schema: "Sales",
                table: "SalesReturns",
                column: "DailyRestrictionId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesReturns_InvoiceId1",
                schema: "Sales",
                table: "SalesReturns",
                column: "InvoiceId1",
                unique: true,
                filter: "[InvoiceId1] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_SalesReturns_ReceiptPermissionId",
                schema: "Sales",
                table: "SalesReturns",
                column: "ReceiptPermissionId");

            migrationBuilder.AddForeignKey(
                name: "FK_SalesReturns_DailyRestrictions_DailyRestrictionId",
                schema: "Sales",
                table: "SalesReturns",
                column: "DailyRestrictionId",
                principalSchema: "Accounting",
                principalTable: "DailyRestrictions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SalesReturns_ReceiptPermissions_ReceiptPermissionId",
                schema: "Sales",
                table: "SalesReturns",
                column: "ReceiptPermissionId",
                principalSchema: "Inventory",
                principalTable: "ReceiptPermissions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SalesReturns_SalesInvoices_InvoiceId1",
                schema: "Sales",
                table: "SalesReturns",
                column: "InvoiceId1",
                principalSchema: "Sales",
                principalTable: "SalesInvoices",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SalesReturns_DailyRestrictions_DailyRestrictionId",
                schema: "Sales",
                table: "SalesReturns");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesReturns_ReceiptPermissions_ReceiptPermissionId",
                schema: "Sales",
                table: "SalesReturns");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesReturns_SalesInvoices_InvoiceId1",
                schema: "Sales",
                table: "SalesReturns");

            migrationBuilder.DropIndex(
                name: "IX_SalesReturns_DailyRestrictionId",
                schema: "Sales",
                table: "SalesReturns");

            migrationBuilder.DropIndex(
                name: "IX_SalesReturns_InvoiceId1",
                schema: "Sales",
                table: "SalesReturns");

            migrationBuilder.DropIndex(
                name: "IX_SalesReturns_ReceiptPermissionId",
                schema: "Sales",
                table: "SalesReturns");

            migrationBuilder.DropColumn(
                name: "DailyRestrictionId",
                schema: "Sales",
                table: "SalesReturns");

            migrationBuilder.DropColumn(
                name: "InvoiceId1",
                schema: "Sales",
                table: "SalesReturns");

            migrationBuilder.DropColumn(
                name: "ReceiptPermissionId",
                schema: "Sales",
                table: "SalesReturns");

            migrationBuilder.DropColumn(
                name: "HasReturns",
                schema: "Sales",
                table: "SalesInvoices");

            migrationBuilder.DropColumn(
                name: "ReturnId",
                schema: "Sales",
                table: "SalesInvoices");
        }
    }
}
