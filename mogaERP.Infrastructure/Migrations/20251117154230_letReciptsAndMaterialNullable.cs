using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mogaERP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class letReciptsAndMaterialNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReceiptPermissionItems_ReceiptPermissions_ReceiptPermissionId",
                schema: "Inventory",
                table: "ReceiptPermissionItems");

            migrationBuilder.RenameTable(
                name: "MaterialIssueItems",
                newName: "MaterialIssueItems",
                newSchema: "Inventory");

            migrationBuilder.AlterColumn<int>(
                name: "ReceiptPermissionId",
                schema: "Inventory",
                table: "ReceiptPermissionItems",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ReceiptPermissionItems_ReceiptPermissions_ReceiptPermissionId",
                schema: "Inventory",
                table: "ReceiptPermissionItems",
                column: "ReceiptPermissionId",
                principalSchema: "Inventory",
                principalTable: "ReceiptPermissions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReceiptPermissionItems_ReceiptPermissions_ReceiptPermissionId",
                schema: "Inventory",
                table: "ReceiptPermissionItems");

            migrationBuilder.RenameTable(
                name: "MaterialIssueItems",
                schema: "Inventory",
                newName: "MaterialIssueItems");

            migrationBuilder.AlterColumn<int>(
                name: "ReceiptPermissionId",
                schema: "Inventory",
                table: "ReceiptPermissionItems",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_ReceiptPermissionItems_ReceiptPermissions_ReceiptPermissionId",
                schema: "Inventory",
                table: "ReceiptPermissionItems",
                column: "ReceiptPermissionId",
                principalSchema: "Inventory",
                principalTable: "ReceiptPermissions",
                principalColumn: "Id");
        }
    }
}
