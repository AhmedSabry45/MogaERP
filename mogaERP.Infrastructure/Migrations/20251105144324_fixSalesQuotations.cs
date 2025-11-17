using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mogaERP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class fixSalesQuotations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PaymentTerms_SalesQuotations_SalesQuotationId",
                schema: "Sales",
                table: "PaymentTerms");

            migrationBuilder.DropForeignKey(
                name: "FK_QuotationItems_SalesQuotations_SalesQuotationId",
                schema: "Sales",
                table: "QuotationItems");

            migrationBuilder.DropIndex(
                name: "IX_QuotationItems_SalesQuotationId",
                schema: "Sales",
                table: "QuotationItems");

            migrationBuilder.DropIndex(
                name: "IX_PaymentTerms_SalesQuotationId",
                schema: "Sales",
                table: "PaymentTerms");

            migrationBuilder.DropColumn(
                name: "SalesQuotationId",
                schema: "Sales",
                table: "QuotationItems");

            migrationBuilder.DropColumn(
                name: "SalesQuotationId",
                schema: "Sales",
                table: "PaymentTerms");

            migrationBuilder.CreateIndex(
                name: "IX_QuotationItems_QuotationId",
                schema: "Sales",
                table: "QuotationItems",
                column: "QuotationId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentTerms_QuotationId",
                schema: "Sales",
                table: "PaymentTerms",
                column: "QuotationId");

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentTerms_SalesQuotations_QuotationId",
                schema: "Sales",
                table: "PaymentTerms",
                column: "QuotationId",
                principalSchema: "Sales",
                principalTable: "SalesQuotations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_QuotationItems_SalesQuotations_QuotationId",
                schema: "Sales",
                table: "QuotationItems",
                column: "QuotationId",
                principalSchema: "Sales",
                principalTable: "SalesQuotations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PaymentTerms_SalesQuotations_QuotationId",
                schema: "Sales",
                table: "PaymentTerms");

            migrationBuilder.DropForeignKey(
                name: "FK_QuotationItems_SalesQuotations_QuotationId",
                schema: "Sales",
                table: "QuotationItems");

            migrationBuilder.DropIndex(
                name: "IX_QuotationItems_QuotationId",
                schema: "Sales",
                table: "QuotationItems");

            migrationBuilder.DropIndex(
                name: "IX_PaymentTerms_QuotationId",
                schema: "Sales",
                table: "PaymentTerms");

            migrationBuilder.AddColumn<int>(
                name: "SalesQuotationId",
                schema: "Sales",
                table: "QuotationItems",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SalesQuotationId",
                schema: "Sales",
                table: "PaymentTerms",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_QuotationItems_SalesQuotationId",
                schema: "Sales",
                table: "QuotationItems",
                column: "SalesQuotationId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentTerms_SalesQuotationId",
                schema: "Sales",
                table: "PaymentTerms",
                column: "SalesQuotationId");

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentTerms_SalesQuotations_SalesQuotationId",
                schema: "Sales",
                table: "PaymentTerms",
                column: "SalesQuotationId",
                principalSchema: "Sales",
                principalTable: "SalesQuotations",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_QuotationItems_SalesQuotations_SalesQuotationId",
                schema: "Sales",
                table: "QuotationItems",
                column: "SalesQuotationId",
                principalSchema: "Sales",
                principalTable: "SalesQuotations",
                principalColumn: "Id");
        }
    }
}
