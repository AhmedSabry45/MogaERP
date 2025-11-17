using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mogaERP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addWithHoldingTaxToReturns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "WithholdingTaxId",
                schema: "Sales",
                table: "ReturnItems",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReturnItems_WithholdingTaxId",
                schema: "Sales",
                table: "ReturnItems",
                column: "WithholdingTaxId");

            migrationBuilder.AddForeignKey(
                name: "FK_ReturnItems_Taxes_WithholdingTaxId",
                schema: "Sales",
                table: "ReturnItems",
                column: "WithholdingTaxId",
                principalSchema: "Sales",
                principalTable: "Taxes",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReturnItems_Taxes_WithholdingTaxId",
                schema: "Sales",
                table: "ReturnItems");

            migrationBuilder.DropIndex(
                name: "IX_ReturnItems_WithholdingTaxId",
                schema: "Sales",
                table: "ReturnItems");

            migrationBuilder.DropColumn(
                name: "WithholdingTaxId",
                schema: "Sales",
                table: "ReturnItems");
        }
    }
}
