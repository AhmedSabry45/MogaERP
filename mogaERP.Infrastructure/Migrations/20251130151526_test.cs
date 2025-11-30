using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mogaERP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class test : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoicePayments_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "SalesInvoicePayments");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoicePayments_AspNetUsers_UpdatedById",
                schema: "Sales",
                table: "SalesInvoicePayments");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoicePayments_SalesInvoices_InvoiceId",
                schema: "Sales",
                table: "SalesInvoicePayments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SalesInvoicePayments",
                schema: "Sales",
                table: "SalesInvoicePayments");

            migrationBuilder.DropIndex(
                name: "IX_SalesInvoicePayments_PaymentDate",
                schema: "Sales",
                table: "SalesInvoicePayments");

            migrationBuilder.DropIndex(
                name: "IX_SalesInvoicePayments_PaymentType",
                schema: "Sales",
                table: "SalesInvoicePayments");

            migrationBuilder.RenameTable(
                name: "SalesInvoicePayments",
                schema: "Sales",
                newName: "InvoicePayment");

            migrationBuilder.RenameIndex(
                name: "IX_SalesInvoicePayments_UpdatedById",
                table: "InvoicePayment",
                newName: "IX_InvoicePayment_UpdatedById");

            migrationBuilder.RenameIndex(
                name: "IX_SalesInvoicePayments_InvoiceId",
                table: "InvoicePayment",
                newName: "IX_InvoicePayment_InvoiceId");

            migrationBuilder.RenameIndex(
                name: "IX_SalesInvoicePayments_CreatedById",
                table: "InvoicePayment",
                newName: "IX_InvoicePayment_CreatedById");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                schema: "Accounting",
                table: "FiscalYears",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "DocumentNumber",
                table: "InvoicePayment",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_InvoicePayment",
                table: "InvoicePayment",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InvoicePayment_AspNetUsers_CreatedById",
                table: "InvoicePayment",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InvoicePayment_AspNetUsers_UpdatedById",
                table: "InvoicePayment",
                column: "UpdatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InvoicePayment_SalesInvoices_InvoiceId",
                table: "InvoicePayment",
                column: "InvoiceId",
                principalSchema: "Sales",
                principalTable: "SalesInvoices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InvoicePayment_AspNetUsers_CreatedById",
                table: "InvoicePayment");

            migrationBuilder.DropForeignKey(
                name: "FK_InvoicePayment_AspNetUsers_UpdatedById",
                table: "InvoicePayment");

            migrationBuilder.DropForeignKey(
                name: "FK_InvoicePayment_SalesInvoices_InvoiceId",
                table: "InvoicePayment");

            migrationBuilder.DropPrimaryKey(
                name: "PK_InvoicePayment",
                table: "InvoicePayment");

            migrationBuilder.DropColumn(
                name: "Status",
                schema: "Accounting",
                table: "FiscalYears");

            migrationBuilder.RenameTable(
                name: "InvoicePayment",
                newName: "SalesInvoicePayments",
                newSchema: "Sales");

            migrationBuilder.RenameIndex(
                name: "IX_InvoicePayment_UpdatedById",
                schema: "Sales",
                table: "SalesInvoicePayments",
                newName: "IX_SalesInvoicePayments_UpdatedById");

            migrationBuilder.RenameIndex(
                name: "IX_InvoicePayment_InvoiceId",
                schema: "Sales",
                table: "SalesInvoicePayments",
                newName: "IX_SalesInvoicePayments_InvoiceId");

            migrationBuilder.RenameIndex(
                name: "IX_InvoicePayment_CreatedById",
                schema: "Sales",
                table: "SalesInvoicePayments",
                newName: "IX_SalesInvoicePayments_CreatedById");

            migrationBuilder.AlterColumn<string>(
                name: "DocumentNumber",
                schema: "Sales",
                table: "SalesInvoicePayments",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_SalesInvoicePayments",
                schema: "Sales",
                table: "SalesInvoicePayments",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoicePayments_PaymentDate",
                schema: "Sales",
                table: "SalesInvoicePayments",
                column: "PaymentDate");

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoicePayments_PaymentType",
                schema: "Sales",
                table: "SalesInvoicePayments",
                column: "PaymentType");

            migrationBuilder.AddForeignKey(
                name: "FK_SalesInvoicePayments_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "SalesInvoicePayments",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SalesInvoicePayments_AspNetUsers_UpdatedById",
                schema: "Sales",
                table: "SalesInvoicePayments",
                column: "UpdatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SalesInvoicePayments_SalesInvoices_InvoiceId",
                schema: "Sales",
                table: "SalesInvoicePayments",
                column: "InvoiceId",
                principalSchema: "Sales",
                principalTable: "SalesInvoices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
