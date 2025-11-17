using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mogaERP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class makeEntryNullableInManufacturing : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ManufacturingOrders_DailyRestrictions_DailyRestrictionId",
                schema: "Manufacturing",
                table: "ManufacturingOrders");

            migrationBuilder.AlterColumn<int>(
                name: "DailyRestrictionId",
                schema: "Manufacturing",
                table: "ManufacturingOrders",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_ManufacturingOrders_DailyRestrictions_DailyRestrictionId",
                schema: "Manufacturing",
                table: "ManufacturingOrders",
                column: "DailyRestrictionId",
                principalSchema: "Accounting",
                principalTable: "DailyRestrictions",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ManufacturingOrders_DailyRestrictions_DailyRestrictionId",
                schema: "Manufacturing",
                table: "ManufacturingOrders");

            migrationBuilder.AlterColumn<int>(
                name: "DailyRestrictionId",
                schema: "Manufacturing",
                table: "ManufacturingOrders",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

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
    }
}
