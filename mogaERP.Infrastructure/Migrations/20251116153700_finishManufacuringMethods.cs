using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mogaERP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class finishManufacuringMethods : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ManufacturingOrderId",
                schema: "Inventory",
                table: "ReceiptPermissions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentOperationName",
                schema: "Manufacturing",
                table: "ManufacturingOrders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "ManufacturingOrderOperation",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ManufacturingOrderId = table.Column<int>(type: "int", nullable: false),
                    OperationId = table.Column<int>(type: "int", nullable: false),
                    OperationName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sequence = table.Column<int>(type: "int", nullable: false),
                    ExpectedHours = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    StartedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedById = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ManufacturingOrderOperation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ManufacturingOrderOperation_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ManufacturingOrderOperation_AspNetUsers_UpdatedById",
                        column: x => x.UpdatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ManufacturingOrderOperation_ManufacturingOrders_ManufacturingOrderId",
                        column: x => x.ManufacturingOrderId,
                        principalSchema: "Manufacturing",
                        principalTable: "ManufacturingOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ManufacturingOrderOperation_ProductionOperationTemplate_OperationId",
                        column: x => x.OperationId,
                        principalTable: "ProductionOperationTemplate",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ManufacturingOrderOperation_CreatedById",
                table: "ManufacturingOrderOperation",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ManufacturingOrderOperation_ManufacturingOrderId",
                table: "ManufacturingOrderOperation",
                column: "ManufacturingOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_ManufacturingOrderOperation_OperationId",
                table: "ManufacturingOrderOperation",
                column: "OperationId");

            migrationBuilder.CreateIndex(
                name: "IX_ManufacturingOrderOperation_UpdatedById",
                table: "ManufacturingOrderOperation",
                column: "UpdatedById");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ManufacturingOrderOperation");

            migrationBuilder.DropColumn(
                name: "ManufacturingOrderId",
                schema: "Inventory",
                table: "ReceiptPermissions");

            migrationBuilder.DropColumn(
                name: "CurrentOperationName",
                schema: "Manufacturing",
                table: "ManufacturingOrders");
        }
    }
}
