using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mogaERP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class removeGroupFromProduct : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Products_ItemGroups_GroupId",
                schema: "Manufacturing",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_GroupId",
                schema: "Manufacturing",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "GroupId",
                schema: "Manufacturing",
                table: "Products");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GroupId",
                schema: "Manufacturing",
                table: "Products",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_GroupId",
                schema: "Manufacturing",
                table: "Products",
                column: "GroupId");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_ItemGroups_GroupId",
                schema: "Manufacturing",
                table: "Products",
                column: "GroupId",
                principalSchema: "Inventory",
                principalTable: "ItemGroups",
                principalColumn: "Id");
        }
    }
}
