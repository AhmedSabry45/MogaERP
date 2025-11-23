using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mogaERP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addStoreIdToBatches : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "StoreId",
                schema: "Inventory",
                table: "ItemBatches",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.CreateIndex(
                name: "IX_ItemBatches_StoreId",
                schema: "Inventory",
                table: "ItemBatches",
                column: "StoreId");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemBatches_Stores_StoreId",
                schema: "Inventory",
                table: "ItemBatches",
                column: "StoreId",
                principalSchema: "Inventory",
                principalTable: "Stores",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemBatches_Stores_StoreId",
                schema: "Inventory",
                table: "ItemBatches");

            migrationBuilder.DropIndex(
                name: "IX_ItemBatches_StoreId",
                schema: "Inventory",
                table: "ItemBatches");

            migrationBuilder.DropColumn(
                name: "StoreId",
                schema: "Inventory",
                table: "ItemBatches");
        }
    }
}
