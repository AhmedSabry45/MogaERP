using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mogaERP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addReciptPermissionToItemBatch : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ReceiptPermissionId",
                schema: "Inventory",
                table: "ItemBatches",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemBatches_ReceiptPermissionId",
                schema: "Inventory",
                table: "ItemBatches",
                column: "ReceiptPermissionId");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemBatches_ReceiptPermissions_ReceiptPermissionId",
                schema: "Inventory",
                table: "ItemBatches",
                column: "ReceiptPermissionId",
                principalSchema: "Inventory",
                principalTable: "ReceiptPermissions",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemBatches_ReceiptPermissions_ReceiptPermissionId",
                schema: "Inventory",
                table: "ItemBatches");

            migrationBuilder.DropIndex(
                name: "IX_ItemBatches_ReceiptPermissionId",
                schema: "Inventory",
                table: "ItemBatches");

            migrationBuilder.DropColumn(
                name: "ReceiptPermissionId",
                schema: "Inventory",
                table: "ItemBatches");
        }
    }
}
