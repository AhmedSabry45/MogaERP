using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mogaERP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addEntriesToManufacturing : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DailyRestrictionId",
                schema: "Manufacturing",
                table: "ManufacturingOrders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ManufacturingOrders_DailyRestrictionId",
                schema: "Manufacturing",
                table: "ManufacturingOrders",
                column: "DailyRestrictionId");

            migrationBuilder.AddForeignKey(
                name: "FK_ManufacturingOrders_DailyRestrictions_DailyRestrictionId",
                schema: "Manufacturing",
                table: "ManufacturingOrders",
                column: "DailyRestrictionId",
                principalSchema: "Accounting",
                principalTable: "DailyRestrictions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ManufacturingOrders_DailyRestrictions_DailyRestrictionId",
                schema: "Manufacturing",
                table: "ManufacturingOrders");

            migrationBuilder.DropIndex(
                name: "IX_ManufacturingOrders_DailyRestrictionId",
                schema: "Manufacturing",
                table: "ManufacturingOrders");

            migrationBuilder.DropColumn(
                name: "DailyRestrictionId",
                schema: "Manufacturing",
                table: "ManufacturingOrders");
        }
    }
}
