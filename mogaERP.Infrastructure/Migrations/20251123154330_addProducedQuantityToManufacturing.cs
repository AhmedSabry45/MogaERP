using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mogaERP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addProducedQuantityToManufacturing : Migration
    {
        /// <inheritdoc />
        /// 

        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
    IF OBJECT_ID('dbo.InvoicePayment', 'U') IS NOT NULL
    BEGIN
        IF OBJECT_ID('FK_InvoicePayment_AspNetUsers_CreatedById', 'F') IS NOT NULL
            ALTER TABLE dbo.InvoicePayment DROP CONSTRAINT FK_InvoicePayment_AspNetUsers_CreatedById;

        IF OBJECT_ID('FK_InvoicePayment_AspNetUsers_UpdatedById', 'F') IS NOT NULL
            ALTER TABLE dbo.InvoicePayment DROP CONSTRAINT FK_InvoicePayment_AspNetUsers_UpdatedById;

        IF OBJECT_ID('FK_InvoicePayment_SalesInvoices_InvoiceId', 'F') IS NOT NULL
            ALTER TABLE dbo.InvoicePayment DROP CONSTRAINT FK_InvoicePayment_SalesInvoices_InvoiceId;
    END
");

            migrationBuilder.RenameColumn(
                name: "Quantity",
                schema: "Manufacturing",
                table: "ManufacturingOrders",
                newName: "RequiredQuantity");

            migrationBuilder.AddColumn<decimal>(
                name: "EfficiencyPercentage",
                schema: "Manufacturing",
                table: "ManufacturingOrders",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "LaborCost",
                schema: "Manufacturing",
                table: "ManufacturingOrders",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "OperatingExpenses",
                schema: "Manufacturing",
                table: "ManufacturingOrders",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ProducedQuantity",
                schema: "Manufacturing",
                table: "ManufacturingOrders",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EfficiencyPercentage",
                schema: "Manufacturing",
                table: "ManufacturingOrders");

            migrationBuilder.DropColumn(
                name: "LaborCost",
                schema: "Manufacturing",
                table: "ManufacturingOrders");

            migrationBuilder.DropColumn(
                name: "OperatingExpenses",
                schema: "Manufacturing",
                table: "ManufacturingOrders");

            migrationBuilder.DropColumn(
                name: "ProducedQuantity",
                schema: "Manufacturing",
                table: "ManufacturingOrders");

            migrationBuilder.RenameColumn(
                name: "RequiredQuantity",
                schema: "Manufacturing",
                table: "ManufacturingOrders",
                newName: "Quantity");
        }
    }
}
