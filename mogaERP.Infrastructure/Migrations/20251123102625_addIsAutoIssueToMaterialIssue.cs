using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mogaERP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addIsAutoIssueToMaterialIssue : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.Sql(@"
    IF OBJECT_ID('InvoicePayment', 'U') IS NOT NULL
    BEGIN
        ALTER TABLE [InvoicePayment] DROP CONSTRAINT [FK_InvoicePayment_AspNetUsers_CreatedById]
    END
    ");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoicePayments_AspNetUsers_CreatedById",
                table: "SalesInvoicePayments");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoicePayments_AspNetUsers_UpdatedById",
                table: "SalesInvoicePayments");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoicePayments_SalesInvoices_InvoiceId",
                table: "SalesInvoicePayments");

            migrationBuilder.DropForeignKey(
                name: "FK_ManufacturingOrderOperation_AspNetUsers_CreatedById",
                table: "ManufacturingOrderOperation");

            migrationBuilder.DropForeignKey(
                name: "FK_ManufacturingOrderOperation_AspNetUsers_UpdatedById",
                table: "ManufacturingOrderOperation");

            migrationBuilder.DropForeignKey(
                name: "FK_ManufacturingOrderOperation_ManufacturingOrders_ManufacturingOrderId",
                table: "ManufacturingOrderOperation");

            migrationBuilder.DropForeignKey(
                name: "FK_ManufacturingOrderOperation_ProductionOperationTemplate_OperationId",
                table: "ManufacturingOrderOperation");

            //migrationBuilder.DropForeignKey(
            //    name: "FK_ReceiptPayment_AspNetUsers_CreatedById",
            //    table: "ReceiptPayment");

            migrationBuilder.DropForeignKey(
                name: "FK_ReceiptPayment_AspNetUsers_UpdatedById",
                table: "ReceiptPayment");

            migrationBuilder.DropForeignKey(
                name: "FK_ReceiptPayment_ReceiptPermissions_ReceiptPermissionId",
                table: "ReceiptPayment");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoices_DailyRestrictions_DailyRestrictionId",
                schema: "Sales",
                table: "SalesInvoices");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoices_MaterialIssuePermissions_MaterialIssuePermissionId",
                schema: "Sales",
                table: "SalesInvoices");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoices_SalesQuotations_QuotationId",
                schema: "Sales",
                table: "SalesInvoices");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesReturns_SalesInvoices_InvoiceId1",
                schema: "Sales",
                table: "SalesReturns");

            migrationBuilder.DropForeignKey(
                name: "FK_TicketMessages_AspNetUsers_SenderId1",
                table: "TicketMessages");

            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_Accounts_AccountId",
                schema: "CRM",
                table: "Tickets");

            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_Contacts_ContactId",
                schema: "CRM",
                table: "Tickets");

            migrationBuilder.DropIndex(
                name: "IX_SalesReturns_InvoiceId1",
                schema: "Sales",
                table: "SalesReturns");

            migrationBuilder.DropIndex(
                name: "IX_TicketMessages_SenderId1",
                table: "TicketMessages");

            migrationBuilder.DropIndex(
                name: "IX_DisbursementRequestItems_DisbursementRequestId",
                table: "DisbursementRequestItems");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ReceiptPayment",
                table: "ReceiptPayment");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ManufacturingOrderOperation",
                table: "ManufacturingOrderOperation");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SalesInvoicePayments",
                table: "SalesInvoicePayments");

            migrationBuilder.DropColumn(
                name: "InvoiceId1",
                schema: "Sales",
                table: "SalesReturns");

            migrationBuilder.DropColumn(
                name: "SenderId1",
                table: "TicketMessages");

            migrationBuilder.RenameTable(
                name: "TicketMessages",
                newName: "TicketMessages",
                newSchema: "CRM");

            migrationBuilder.RenameTable(
                name: "ItemAverageCosts",
                newName: "ItemAverageCosts",
                newSchema: "Inventory");

            migrationBuilder.RenameTable(
                name: "DisbursementRequestItems",
                newName: "DisbursementRequestItems",
                newSchema: "Inventory");

            migrationBuilder.RenameTable(
                name: "ReceiptPayment",
                newName: "ReceiptPayments",
                newSchema: "Inventory");

            migrationBuilder.RenameTable(
                name: "ManufacturingOrderOperation",
                newName: "ManufacturingOrderOperations",
                newSchema: "Manufacturing");

            migrationBuilder.RenameTable(
                name: "SalesInvoicePayments",
                newName: "SalesInvoicePayments",
                newSchema: "Sales");

            migrationBuilder.RenameIndex(
                name: "IX_ReceiptPayment_UpdatedById",
                schema: "Inventory",
                table: "ReceiptPayments",
                newName: "IX_ReceiptPayments_UpdatedById");

            migrationBuilder.RenameIndex(
                name: "IX_ReceiptPayment_ReceiptPermissionId",
                schema: "Inventory",
                table: "ReceiptPayments",
                newName: "IX_ReceiptPayments_ReceiptPermissionId");

            migrationBuilder.RenameIndex(
                name: "IX_ReceiptPayment_CreatedById",
                schema: "Inventory",
                table: "ReceiptPayments",
                newName: "IX_ReceiptPayments_CreatedById");

            migrationBuilder.RenameIndex(
                name: "IX_ManufacturingOrderOperation_UpdatedById",
                schema: "Manufacturing",
                table: "ManufacturingOrderOperations",
                newName: "IX_ManufacturingOrderOperations_UpdatedById");

            migrationBuilder.RenameIndex(
                name: "IX_ManufacturingOrderOperation_OperationId",
                schema: "Manufacturing",
                table: "ManufacturingOrderOperations",
                newName: "IX_ManufacturingOrderOperations_OperationId");

            migrationBuilder.RenameIndex(
                name: "IX_ManufacturingOrderOperation_ManufacturingOrderId",
                schema: "Manufacturing",
                table: "ManufacturingOrderOperations",
                newName: "IX_ManufacturingOrderOperations_ManufacturingOrderId");

            migrationBuilder.RenameIndex(
                name: "IX_ManufacturingOrderOperation_CreatedById",
                schema: "Manufacturing",
                table: "ManufacturingOrderOperations",
                newName: "IX_ManufacturingOrderOperations_CreatedById");

            migrationBuilder.RenameIndex(
                name: "IX_SalesInvoicePayments_UpdatedById",
                schema: "Sales",
                table: "SalesInvoicePayments",
                newName: "IX_SalesInvoicePayments_UpdatedById");

            migrationBuilder.RenameIndex(
                name: "IX_SalesInvoicePayments_InvoiceId",
                schema: "Sales",
                table: "SalesInvoicePayments",
                newName: "IX_SalesInvoicePayments_InvoiceId");

            migrationBuilder.RenameIndex(
                name: "IX_SalesInvoicePayments_CreatedById",
                schema: "Sales",
                table: "SalesInvoicePayments",
                newName: "IX_SalesInvoicePayments_CreatedById");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                schema: "CRM",
                table: "Tickets",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Priority",
                schema: "CRM",
                table: "Tickets",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "CRM",
                table: "Tickets",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000);

            migrationBuilder.AddColumn<int>(
                name: "InvoiceId",
                schema: "Sales",
                table: "SalesQuotations",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "Sales",
                table: "SalesInvoices",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "RemainingAmount",
                schema: "Inventory",
                table: "ReceiptPermissions",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "PaidAmount",
                schema: "Inventory",
                table: "ReceiptPermissions",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<bool>(
                name: "IsAutoIssue",
                schema: "Inventory",
                table: "MaterialIssuePermissions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "OrderStatus",
                schema: "Manufacturing",
                table: "ManufacturingOrders",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "SenderId",
                schema: "CRM",
                table: "TicketMessages",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Message",
                schema: "CRM",
                table: "TicketMessages",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<bool>(
                name: "IsFromCustomer",
                schema: "CRM",
                table: "TicketMessages",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<decimal>(
                name: "AverageCost",
                schema: "Inventory",
                table: "ItemAverageCosts",
                type: "decimal(18,6)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<string>(
                name: "PaymentType",
                schema: "Inventory",
                table: "ReceiptPayments",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "DocumentNumber",
                schema: "Inventory",
                table: "ReceiptPayments",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                schema: "Manufacturing",
                table: "ManufacturingOrderOperations",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "OperationName",
                schema: "Manufacturing",
                table: "ManufacturingOrderOperations",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<decimal>(
                name: "ExpectedHours",
                schema: "Manufacturing",
                table: "ManufacturingOrderOperations",
                type: "decimal(8,2)",
                nullable: true,
                oldClrType: typeof(double),
                oldType: "float",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DocumentNumber",
                schema: "Sales",
                table: "SalesInvoicePayments",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ReceiptPayments",
                schema: "Inventory",
                table: "ReceiptPayments",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ManufacturingOrderOperations",
                schema: "Manufacturing",
                table: "ManufacturingOrderOperations",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SalesInvoicePayments",
                schema: "Sales",
                table: "SalesInvoicePayments",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_AccountId_Status",
                schema: "CRM",
                table: "Tickets",
                columns: new[] { "AccountId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_Priority",
                schema: "CRM",
                table: "Tickets",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_Status",
                schema: "CRM",
                table: "Tickets",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_Status_Priority",
                schema: "CRM",
                table: "Tickets",
                columns: new[] { "Status", "Priority" });

            migrationBuilder.CreateIndex(
                name: "IX_SalesQuotations_InvoiceId",
                schema: "Sales",
                table: "SalesQuotations",
                column: "InvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoices_Date",
                schema: "Sales",
                table: "SalesInvoices",
                column: "Date");

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoices_InvoiceNumber",
                schema: "Sales",
                table: "SalesInvoices",
                column: "InvoiceNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoices_ReturnId",
                schema: "Sales",
                table: "SalesInvoices",
                column: "ReturnId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoices_Status",
                schema: "Sales",
                table: "SalesInvoices",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_DisbursementRequests_Number",
                schema: "Inventory",
                table: "DisbursementRequests",
                column: "Number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TicketMessages_IsFromCustomer",
                schema: "CRM",
                table: "TicketMessages",
                column: "IsFromCustomer");

            migrationBuilder.CreateIndex(
                name: "IX_TicketMessages_SenderId",
                schema: "CRM",
                table: "TicketMessages",
                column: "SenderId");

            migrationBuilder.CreateIndex(
                name: "IX_TicketMessages_SentAt",
                schema: "CRM",
                table: "TicketMessages",
                column: "SentAt",
                descending: new bool[0]);

            migrationBuilder.CreateIndex(
                name: "IX_TicketMessages_TicketId_SentAt_Desc",
                schema: "CRM",
                table: "TicketMessages",
                columns: new[] { "TicketId", "SentAt" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "IX_ItemAverageCost_ItemId_Date",
                schema: "Inventory",
                table: "ItemAverageCosts",
                columns: new[] { "ItemId", "AverageDate" });

            migrationBuilder.CreateIndex(
                name: "IX_ItemAverageCosts_AverageDate",
                schema: "Inventory",
                table: "ItemAverageCosts",
                column: "AverageDate");

            migrationBuilder.CreateIndex(
                name: "IX_DisbursementRequestItems_DisbursementRequestId_ItemId",
                schema: "Inventory",
                table: "DisbursementRequestItems",
                columns: new[] { "DisbursementRequestId", "ItemId" });

            migrationBuilder.CreateIndex(
                name: "IX_ManufacturingOrderOperations_ManufacturingOrderId_Sequence",
                schema: "Manufacturing",
                table: "ManufacturingOrderOperations",
                columns: new[] { "ManufacturingOrderId", "Sequence" });

            migrationBuilder.CreateIndex(
                name: "IX_ManufacturingOrderOperations_Sequence",
                schema: "Manufacturing",
                table: "ManufacturingOrderOperations",
                column: "Sequence");

            migrationBuilder.CreateIndex(
                name: "IX_ManufacturingOrderOperations_Status",
                schema: "Manufacturing",
                table: "ManufacturingOrderOperations",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_ManufacturingOrderOperations_Status_StartedAt",
                schema: "Manufacturing",
                table: "ManufacturingOrderOperations",
                columns: new[] { "Status", "StartedAt" },
                filter: "[Status] IN ('InProgress', 'Pending')");

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoicePayments_PaymentDate",
                schema: "Sales",
                table: "SalesInvoicePayments",
                column: "PaymentDate");

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoicePayments_PaymentType",
                schema: "Sales",
                table: "SalesInvoicePayments",
                column: "PaymentType");

            migrationBuilder.AddForeignKey(
                name: "FK_ManufacturingOrderOperations_AspNetUsers_CreatedById",
                schema: "Manufacturing",
                table: "ManufacturingOrderOperations",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ManufacturingOrderOperations_AspNetUsers_UpdatedById",
                schema: "Manufacturing",
                table: "ManufacturingOrderOperations",
                column: "UpdatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ManufacturingOrderOperations_ManufacturingOrders_ManufacturingOrderId",
                schema: "Manufacturing",
                table: "ManufacturingOrderOperations",
                column: "ManufacturingOrderId",
                principalSchema: "Manufacturing",
                principalTable: "ManufacturingOrders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ManufacturingOrderOperations_ProductionOperationTemplate_OperationId",
                schema: "Manufacturing",
                table: "ManufacturingOrderOperations",
                column: "OperationId",
                principalTable: "ProductionOperationTemplate",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ReceiptPayments_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "ReceiptPayments",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ReceiptPayments_AspNetUsers_UpdatedById",
                schema: "Inventory",
                table: "ReceiptPayments",
                column: "UpdatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ReceiptPayments_ReceiptPermissions_ReceiptPermissionId",
                schema: "Inventory",
                table: "ReceiptPayments",
                column: "ReceiptPermissionId",
                principalSchema: "Inventory",
                principalTable: "ReceiptPermissions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SalesInvoicePayments_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "SalesInvoicePayments",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SalesInvoicePayments_AspNetUsers_UpdatedById",
                schema: "Sales",
                table: "SalesInvoicePayments",
                column: "UpdatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SalesInvoicePayments_SalesInvoices_InvoiceId",
                schema: "Sales",
                table: "SalesInvoicePayments",
                column: "InvoiceId",
                principalSchema: "Sales",
                principalTable: "SalesInvoices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SalesInvoices_DailyRestrictions_DailyRestrictionId",
                schema: "Sales",
                table: "SalesInvoices",
                column: "DailyRestrictionId",
                principalSchema: "Accounting",
                principalTable: "DailyRestrictions",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_SalesInvoices_MaterialIssuePermissions_MaterialIssuePermissionId",
                schema: "Sales",
                table: "SalesInvoices",
                column: "MaterialIssuePermissionId",
                principalSchema: "Inventory",
                principalTable: "MaterialIssuePermissions",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_SalesInvoices_SalesQuotations_QuotationId",
                schema: "Sales",
                table: "SalesInvoices",
                column: "QuotationId",
                principalSchema: "Sales",
                principalTable: "SalesQuotations",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_SalesInvoices_SalesReturns_ReturnId",
                schema: "Sales",
                table: "SalesInvoices",
                column: "ReturnId",
                principalSchema: "Sales",
                principalTable: "SalesReturns",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_SalesQuotations_SalesInvoices_InvoiceId",
                schema: "Sales",
                table: "SalesQuotations",
                column: "InvoiceId",
                principalSchema: "Sales",
                principalTable: "SalesInvoices",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TicketMessages_AspNetUsers_SenderId",
                schema: "CRM",
                table: "TicketMessages",
                column: "SenderId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_Accounts_AccountId",
                schema: "CRM",
                table: "Tickets",
                column: "AccountId",
                principalSchema: "CRM",
                principalTable: "Accounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_Contacts_ContactId",
                schema: "CRM",
                table: "Tickets",
                column: "ContactId",
                principalSchema: "CRM",
                principalTable: "Contacts",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ManufacturingOrderOperations_AspNetUsers_CreatedById",
                schema: "Manufacturing",
                table: "ManufacturingOrderOperations");

            migrationBuilder.DropForeignKey(
                name: "FK_ManufacturingOrderOperations_AspNetUsers_UpdatedById",
                schema: "Manufacturing",
                table: "ManufacturingOrderOperations");

            migrationBuilder.DropForeignKey(
                name: "FK_ManufacturingOrderOperations_ManufacturingOrders_ManufacturingOrderId",
                schema: "Manufacturing",
                table: "ManufacturingOrderOperations");

            migrationBuilder.DropForeignKey(
                name: "FK_ManufacturingOrderOperations_ProductionOperationTemplate_OperationId",
                schema: "Manufacturing",
                table: "ManufacturingOrderOperations");

            migrationBuilder.DropForeignKey(
                name: "FK_ReceiptPayments_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "ReceiptPayments");

            migrationBuilder.DropForeignKey(
                name: "FK_ReceiptPayments_AspNetUsers_UpdatedById",
                schema: "Inventory",
                table: "ReceiptPayments");

            migrationBuilder.DropForeignKey(
                name: "FK_ReceiptPayments_ReceiptPermissions_ReceiptPermissionId",
                schema: "Inventory",
                table: "ReceiptPayments");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoicePayments_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "SalesInvoicePayments");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoicePayments_AspNetUsers_UpdatedById",
                schema: "Sales",
                table: "SalesInvoicePayments");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoicePayments_SalesInvoices_InvoiceId",
                schema: "Sales",
                table: "SalesInvoicePayments");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoices_DailyRestrictions_DailyRestrictionId",
                schema: "Sales",
                table: "SalesInvoices");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoices_MaterialIssuePermissions_MaterialIssuePermissionId",
                schema: "Sales",
                table: "SalesInvoices");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoices_SalesQuotations_QuotationId",
                schema: "Sales",
                table: "SalesInvoices");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoices_SalesReturns_ReturnId",
                schema: "Sales",
                table: "SalesInvoices");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesQuotations_SalesInvoices_InvoiceId",
                schema: "Sales",
                table: "SalesQuotations");

            migrationBuilder.DropForeignKey(
                name: "FK_TicketMessages_AspNetUsers_SenderId",
                schema: "CRM",
                table: "TicketMessages");

            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_Accounts_AccountId",
                schema: "CRM",
                table: "Tickets");

            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_Contacts_ContactId",
                schema: "CRM",
                table: "Tickets");

            migrationBuilder.DropIndex(
                name: "IX_Tickets_AccountId_Status",
                schema: "CRM",
                table: "Tickets");

            migrationBuilder.DropIndex(
                name: "IX_Tickets_Priority",
                schema: "CRM",
                table: "Tickets");

            migrationBuilder.DropIndex(
                name: "IX_Tickets_Status",
                schema: "CRM",
                table: "Tickets");

            migrationBuilder.DropIndex(
                name: "IX_Tickets_Status_Priority",
                schema: "CRM",
                table: "Tickets");

            migrationBuilder.DropIndex(
                name: "IX_SalesQuotations_InvoiceId",
                schema: "Sales",
                table: "SalesQuotations");

            migrationBuilder.DropIndex(
                name: "IX_SalesInvoices_Date",
                schema: "Sales",
                table: "SalesInvoices");

            migrationBuilder.DropIndex(
                name: "IX_SalesInvoices_InvoiceNumber",
                schema: "Sales",
                table: "SalesInvoices");

            migrationBuilder.DropIndex(
                name: "IX_SalesInvoices_ReturnId",
                schema: "Sales",
                table: "SalesInvoices");

            migrationBuilder.DropIndex(
                name: "IX_SalesInvoices_Status",
                schema: "Sales",
                table: "SalesInvoices");

            migrationBuilder.DropIndex(
                name: "IX_DisbursementRequests_Number",
                schema: "Inventory",
                table: "DisbursementRequests");

            migrationBuilder.DropIndex(
                name: "IX_TicketMessages_IsFromCustomer",
                schema: "CRM",
                table: "TicketMessages");

            migrationBuilder.DropIndex(
                name: "IX_TicketMessages_SenderId",
                schema: "CRM",
                table: "TicketMessages");

            migrationBuilder.DropIndex(
                name: "IX_TicketMessages_SentAt",
                schema: "CRM",
                table: "TicketMessages");

            migrationBuilder.DropIndex(
                name: "IX_TicketMessages_TicketId_SentAt_Desc",
                schema: "CRM",
                table: "TicketMessages");

            migrationBuilder.DropIndex(
                name: "IX_ItemAverageCost_ItemId_Date",
                schema: "Inventory",
                table: "ItemAverageCosts");

            migrationBuilder.DropIndex(
                name: "IX_ItemAverageCosts_AverageDate",
                schema: "Inventory",
                table: "ItemAverageCosts");

            migrationBuilder.DropIndex(
                name: "IX_DisbursementRequestItems_DisbursementRequestId_ItemId",
                schema: "Inventory",
                table: "DisbursementRequestItems");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SalesInvoicePayments",
                schema: "Sales",
                table: "SalesInvoicePayments");

            migrationBuilder.DropIndex(
                name: "IX_SalesInvoicePayments_PaymentDate",
                schema: "Sales",
                table: "SalesInvoicePayments");

            migrationBuilder.DropIndex(
                name: "IX_SalesInvoicePayments_PaymentType",
                schema: "Sales",
                table: "SalesInvoicePayments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ReceiptPayments",
                schema: "Inventory",
                table: "ReceiptPayments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ManufacturingOrderOperations",
                schema: "Manufacturing",
                table: "ManufacturingOrderOperations");

            migrationBuilder.DropIndex(
                name: "IX_ManufacturingOrderOperations_ManufacturingOrderId_Sequence",
                schema: "Manufacturing",
                table: "ManufacturingOrderOperations");

            migrationBuilder.DropIndex(
                name: "IX_ManufacturingOrderOperations_Sequence",
                schema: "Manufacturing",
                table: "ManufacturingOrderOperations");

            migrationBuilder.DropIndex(
                name: "IX_ManufacturingOrderOperations_Status",
                schema: "Manufacturing",
                table: "ManufacturingOrderOperations");

            migrationBuilder.DropIndex(
                name: "IX_ManufacturingOrderOperations_Status_StartedAt",
                schema: "Manufacturing",
                table: "ManufacturingOrderOperations");

            migrationBuilder.DropColumn(
                name: "InvoiceId",
                schema: "Sales",
                table: "SalesQuotations");

            migrationBuilder.DropColumn(
                name: "IsAutoIssue",
                schema: "Inventory",
                table: "MaterialIssuePermissions");

            migrationBuilder.RenameTable(
                name: "TicketMessages",
                schema: "CRM",
                newName: "TicketMessages");

            migrationBuilder.RenameTable(
                name: "ItemAverageCosts",
                schema: "Inventory",
                newName: "ItemAverageCosts");

            migrationBuilder.RenameTable(
                name: "DisbursementRequestItems",
                schema: "Inventory",
                newName: "DisbursementRequestItems");

            migrationBuilder.RenameTable(
                name: "SalesInvoicePayments",
                schema: "Sales",
                newName: "SalesInvoicePayments");

            migrationBuilder.RenameTable(
                name: "ReceiptPayments",
                schema: "Inventory",
                newName: "ReceiptPayment");

            migrationBuilder.RenameTable(
                name: "ManufacturingOrderOperations",
                schema: "Manufacturing",
                newName: "ManufacturingOrderOperation");

            migrationBuilder.RenameIndex(
                name: "IX_SalesInvoicePayments_UpdatedById",
                table: "SalesInvoicePayments",
                newName: "IX_SalesInvoicePayments_UpdatedById");

            migrationBuilder.RenameIndex(
                name: "IX_SalesInvoicePayments_InvoiceId",
                table: "SalesInvoicePayments",
                newName: "IX_SalesInvoicePayments_InvoiceId");

            migrationBuilder.RenameIndex(
                name: "IX_SalesInvoicePayments_CreatedById",
                table: "SalesInvoicePayments",
                newName: "IX_SalesInvoicePayments_CreatedById");

            migrationBuilder.RenameIndex(
                name: "IX_ReceiptPayments_UpdatedById",
                table: "ReceiptPayment",
                newName: "IX_ReceiptPayment_UpdatedById");

            migrationBuilder.RenameIndex(
                name: "IX_ReceiptPayments_ReceiptPermissionId",
                table: "ReceiptPayment",
                newName: "IX_ReceiptPayment_ReceiptPermissionId");

            migrationBuilder.RenameIndex(
                name: "IX_ReceiptPayments_CreatedById",
                table: "ReceiptPayment",
                newName: "IX_ReceiptPayment_CreatedById");

            migrationBuilder.RenameIndex(
                name: "IX_ManufacturingOrderOperations_UpdatedById",
                table: "ManufacturingOrderOperation",
                newName: "IX_ManufacturingOrderOperation_UpdatedById");

            migrationBuilder.RenameIndex(
                name: "IX_ManufacturingOrderOperations_OperationId",
                table: "ManufacturingOrderOperation",
                newName: "IX_ManufacturingOrderOperation_OperationId");

            migrationBuilder.RenameIndex(
                name: "IX_ManufacturingOrderOperations_ManufacturingOrderId",
                table: "ManufacturingOrderOperation",
                newName: "IX_ManufacturingOrderOperation_ManufacturingOrderId");

            migrationBuilder.RenameIndex(
                name: "IX_ManufacturingOrderOperations_CreatedById",
                table: "ManufacturingOrderOperation",
                newName: "IX_ManufacturingOrderOperation_CreatedById");

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                schema: "CRM",
                table: "Tickets",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<int>(
                name: "Priority",
                schema: "CRM",
                table: "Tickets",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "CRM",
                table: "Tickets",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000);

            migrationBuilder.AddColumn<int>(
                name: "InvoiceId1",
                schema: "Sales",
                table: "SalesReturns",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "Sales",
                table: "SalesInvoices",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "RemainingAmount",
                schema: "Inventory",
                table: "ReceiptPermissions",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldDefaultValue: 0m);

            migrationBuilder.AlterColumn<decimal>(
                name: "PaidAmount",
                schema: "Inventory",
                table: "ReceiptPermissions",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldDefaultValue: 0m);

            migrationBuilder.AlterColumn<int>(
                name: "OrderStatus",
                schema: "Manufacturing",
                table: "ManufacturingOrders",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "SenderId",
                table: "TicketMessages",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Message",
                table: "TicketMessages",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(4000)",
                oldMaxLength: 4000);

            migrationBuilder.AlterColumn<bool>(
                name: "IsFromCustomer",
                table: "TicketMessages",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "SenderId1",
                table: "TicketMessages",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "AverageCost",
                table: "ItemAverageCosts",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,6)");

            migrationBuilder.AlterColumn<string>(
                name: "DocumentNumber",
                table: "SalesInvoicePayments",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "PaymentType",
                table: "ReceiptPayment",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "DocumentNumber",
                table: "ReceiptPayment",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "ManufacturingOrderOperation",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "OperationName",
                table: "ManufacturingOrderOperation",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<double>(
                name: "ExpectedHours",
                table: "ManufacturingOrderOperation",
                type: "float",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(8,2)",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_SalesInvoicePayments",
                table: "SalesInvoicePayments",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ReceiptPayment",
                table: "ReceiptPayment",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ManufacturingOrderOperation",
                table: "ManufacturingOrderOperation",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_SalesReturns_InvoiceId1",
                schema: "Sales",
                table: "SalesReturns",
                column: "InvoiceId1",
                unique: true,
                filter: "[InvoiceId1] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_TicketMessages_SenderId1",
                table: "TicketMessages",
                column: "SenderId1");

            migrationBuilder.CreateIndex(
                name: "IX_DisbursementRequestItems_DisbursementRequestId",
                table: "DisbursementRequestItems",
                column: "DisbursementRequestId");

            migrationBuilder.AddForeignKey(
                name: "FK_SalesInvoicePayments_AspNetUsers_CreatedById",
                table: "SalesInvoicePayments",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SalesInvoicePayments_AspNetUsers_UpdatedById",
                table: "SalesInvoicePayments",
                column: "UpdatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SalesInvoicePayments_SalesInvoices_InvoiceId",
                table: "SalesInvoicePayments",
                column: "InvoiceId",
                principalSchema: "Sales",
                principalTable: "SalesInvoices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ManufacturingOrderOperation_AspNetUsers_CreatedById",
                table: "ManufacturingOrderOperation",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ManufacturingOrderOperation_AspNetUsers_UpdatedById",
                table: "ManufacturingOrderOperation",
                column: "UpdatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ManufacturingOrderOperation_ManufacturingOrders_ManufacturingOrderId",
                table: "ManufacturingOrderOperation",
                column: "ManufacturingOrderId",
                principalSchema: "Manufacturing",
                principalTable: "ManufacturingOrders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ManufacturingOrderOperation_ProductionOperationTemplate_OperationId",
                table: "ManufacturingOrderOperation",
                column: "OperationId",
                principalTable: "ProductionOperationTemplate",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            //migrationBuilder.AddForeignKey(
            //    name: "FK_ReceiptPayment_AspNetUsers_CreatedById",
            //    table: "ReceiptPayment",
            //    column: "CreatedById",
            //    principalTable: "AspNetUsers",
            //    principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ReceiptPayment_AspNetUsers_UpdatedById",
                table: "ReceiptPayment",
                column: "UpdatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ReceiptPayment_ReceiptPermissions_ReceiptPermissionId",
                table: "ReceiptPayment",
                column: "ReceiptPermissionId",
                principalSchema: "Inventory",
                principalTable: "ReceiptPermissions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SalesInvoices_DailyRestrictions_DailyRestrictionId",
                schema: "Sales",
                table: "SalesInvoices",
                column: "DailyRestrictionId",
                principalSchema: "Accounting",
                principalTable: "DailyRestrictions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SalesInvoices_MaterialIssuePermissions_MaterialIssuePermissionId",
                schema: "Sales",
                table: "SalesInvoices",
                column: "MaterialIssuePermissionId",
                principalSchema: "Inventory",
                principalTable: "MaterialIssuePermissions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SalesInvoices_SalesQuotations_QuotationId",
                schema: "Sales",
                table: "SalesInvoices",
                column: "QuotationId",
                principalSchema: "Sales",
                principalTable: "SalesQuotations",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SalesReturns_SalesInvoices_InvoiceId1",
                schema: "Sales",
                table: "SalesReturns",
                column: "InvoiceId1",
                principalSchema: "Sales",
                principalTable: "SalesInvoices",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TicketMessages_AspNetUsers_SenderId1",
                table: "TicketMessages",
                column: "SenderId1",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_Accounts_AccountId",
                schema: "CRM",
                table: "Tickets",
                column: "AccountId",
                principalSchema: "CRM",
                principalTable: "Accounts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_Contacts_ContactId",
                schema: "CRM",
                table: "Tickets",
                column: "ContactId",
                principalSchema: "CRM",
                principalTable: "Contacts",
                principalColumn: "Id");
        }
    }
}
