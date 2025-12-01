using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mogaERP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class baseEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AccountingGuidances_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "AccountingGuidances");

            migrationBuilder.DropForeignKey(
                name: "FK_Accounts_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "Accounts");

            migrationBuilder.DropForeignKey(
                name: "FK_AccountTypes_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "AccountTypes");

            migrationBuilder.DropForeignKey(
                name: "FK_AdditionNotices_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "AdditionNotices");

            migrationBuilder.DropForeignKey(
                name: "FK_Attendance_AspNetUsers_CreatedById",
                schema: "HR",
                table: "Attendance");

            migrationBuilder.DropForeignKey(
                name: "FK_AttendanceSalaries_AspNetUsers_CreatedById",
                schema: "HR",
                table: "AttendanceSalaries");

            migrationBuilder.DropForeignKey(
                name: "FK_Banks_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "Banks");

            migrationBuilder.DropForeignKey(
                name: "FK_BillOfMaterials_AspNetUsers_CreatedById",
                schema: "Manufacturing",
                table: "BillOfMaterials");

            migrationBuilder.DropForeignKey(
                name: "FK_Branches_AspNetUsers_CreatedById",
                schema: "MasterData",
                table: "Branches");

            migrationBuilder.DropForeignKey(
                name: "FK_CallActivities_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "CallActivities");

            migrationBuilder.DropForeignKey(
                name: "FK_CallCenterSettings_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "CallCenterSettings");

            migrationBuilder.DropForeignKey(
                name: "FK_CallLogs_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "CallLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_CallQueues_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "CallQueues");

            migrationBuilder.DropForeignKey(
                name: "FK_Campaigns_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "Campaigns");

            migrationBuilder.DropForeignKey(
                name: "FK_ClientContracts_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "ClientContracts");

            migrationBuilder.DropForeignKey(
                name: "FK_Contacts_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "Contacts");

            migrationBuilder.DropForeignKey(
                name: "FK_ContractAttachment_AspNetUsers_CreatedById",
                table: "ContractAttachment");

            migrationBuilder.DropForeignKey(
                name: "FK_Customers_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "Customers");

            migrationBuilder.DropForeignKey(
                name: "FK_DailyRestrictions_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "DailyRestrictions");

            migrationBuilder.DropForeignKey(
                name: "FK_DebitNotices_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "DebitNotices");

            migrationBuilder.DropForeignKey(
                name: "FK_DisbursementRequests_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "DisbursementRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_DispensePermissions_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "DispensePermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeSalaries_AspNetUsers_CreatedById",
                schema: "HR",
                table: "EmployeeSalaries");

            migrationBuilder.DropForeignKey(
                name: "FK_FiscalYears_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "FiscalYears");

            migrationBuilder.DropForeignKey(
                name: "FK_FollowUpActivities_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "FollowUpActivities");

            migrationBuilder.DropForeignKey(
                name: "FK_InvoicePayment_AspNetUsers_CreatedById",
                table: "InvoicePayment");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemBatches_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "ItemBatches");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemGroups_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "ItemGroups");

            migrationBuilder.DropForeignKey(
                name: "FK_Items_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "Items");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemUnits_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "ItemUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_JobDepartments_AspNetUsers_CreatedById",
                schema: "HR",
                table: "JobDepartments");

            migrationBuilder.DropForeignKey(
                name: "FK_JobLevels_AspNetUsers_CreatedById",
                schema: "HR",
                table: "JobLevels");

            migrationBuilder.DropForeignKey(
                name: "FK_JobTitles_AspNetUsers_CreatedById",
                schema: "HR",
                table: "JobTitles");

            migrationBuilder.DropForeignKey(
                name: "FK_JobTypes_AspNetUsers_CreatedById",
                schema: "HR",
                table: "JobTypes");

            migrationBuilder.DropForeignKey(
                name: "FK_Leads_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "Leads");

            migrationBuilder.DropForeignKey(
                name: "FK_MainGroups_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "MainGroups");

            migrationBuilder.DropForeignKey(
                name: "FK_ManufacturingOrderItems_AspNetUsers_CreatedById",
                schema: "Manufacturing",
                table: "ManufacturingOrderItems");

            migrationBuilder.DropForeignKey(
                name: "FK_ManufacturingOrders_AspNetUsers_CreatedById",
                schema: "Manufacturing",
                table: "ManufacturingOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialIssueBatches_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "MaterialIssueBatches");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialIssuePermissions_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "MaterialIssuePermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_MeetingActivities_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "MeetingActivities");

            migrationBuilder.DropForeignKey(
                name: "FK_Opportunities_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "Opportunities");

            migrationBuilder.DropForeignKey(
                name: "FK_PaymentTerms_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "PaymentTerms");

            migrationBuilder.DropForeignKey(
                name: "FK_PriceQuotations_AspNetUsers_CreatedById",
                schema: "Procurement",
                table: "PriceQuotations");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_AspNetUsers_CreatedById",
                schema: "Manufacturing",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Projects_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "Projects");

            migrationBuilder.DropForeignKey(
                name: "FK_Punishments_AspNetUsers_CreatedById",
                schema: "HR",
                table: "Punishments");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseOrders_AspNetUsers_CreatedById",
                schema: "Procurement",
                table: "PurchaseOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseRequests_AspNetUsers_CreatedById",
                schema: "Procurement",
                table: "PurchaseRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_QuotationItems_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "QuotationItems");

            migrationBuilder.DropForeignKey(
                name: "FK_ReceiptPayment_AspNetUsers_CreatedById",
                table: "ReceiptPayment");

            migrationBuilder.DropForeignKey(
                name: "FK_ReceiptPermissions_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "ReceiptPermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_RestrictionTypes_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "RestrictionTypes");

            migrationBuilder.DropForeignKey(
                name: "FK_ReturnItems_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "ReturnItems");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoiceItems_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "SalesInvoiceItems");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoices_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "SalesInvoices");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesQuotations_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "SalesQuotations");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesReturns_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "SalesReturns");

            migrationBuilder.DropForeignKey(
                name: "FK_Staff_AspNetUsers_CreatedById",
                schema: "HR",
                table: "Staff");

            migrationBuilder.DropForeignKey(
                name: "FK_StaffAttachments_AspNetUsers_CreatedById",
                schema: "HR",
                table: "StaffAttachments");

            migrationBuilder.DropForeignKey(
                name: "FK_Stores_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "Stores");

            migrationBuilder.DropForeignKey(
                name: "FK_StoreTypes_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "StoreTypes");

            migrationBuilder.DropForeignKey(
                name: "FK_Suppliers_AspNetUsers_CreatedById",
                schema: "Procurement",
                table: "Suppliers");

            migrationBuilder.DropForeignKey(
                name: "FK_SupplyReceipts_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "SupplyReceipts");

            migrationBuilder.DropForeignKey(
                name: "FK_TaskAttachments_AspNetUsers_CreatedById",
                schema: "HR",
                table: "TaskAttachments");

            migrationBuilder.DropForeignKey(
                name: "FK_TaskManagements_AspNetUsers_CreatedById",
                schema: "HR",
                table: "TaskManagements");

            migrationBuilder.DropForeignKey(
                name: "FK_Taxes_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "Taxes");

            migrationBuilder.DropForeignKey(
                name: "FK_TicketMessages_AspNetUsers_CreatedById",
                table: "TicketMessages");

            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "Tickets");

            migrationBuilder.DropForeignKey(
                name: "FK_Treasuries_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "Treasuries");

            migrationBuilder.DropForeignKey(
                name: "FK_TreasuryMovements_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "TreasuryMovements");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Accounting",
                table: "TreasuryMovements",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Accounting",
                table: "Treasuries",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "CRM",
                table: "Tickets",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                table: "TicketMessages",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Sales",
                table: "Taxes",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "HR",
                table: "TaskManagements",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "HR",
                table: "TaskAttachments",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Accounting",
                table: "SupplyReceipts",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Procurement",
                table: "Suppliers",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Inventory",
                table: "StoreTypes",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Inventory",
                table: "Stores",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "HR",
                table: "StaffAttachments",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "HR",
                table: "Staff",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Sales",
                table: "SalesReturns",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Sales",
                table: "SalesQuotations",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Sales",
                table: "SalesInvoices",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Sales",
                table: "SalesInvoiceItems",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Sales",
                table: "ReturnItems",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Accounting",
                table: "RestrictionTypes",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Inventory",
                table: "ReceiptPermissions",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                table: "ReceiptPayment",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Sales",
                table: "QuotationItems",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Procurement",
                table: "PurchaseRequests",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Procurement",
                table: "PurchaseOrders",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "HR",
                table: "Punishments",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Sales",
                table: "Projects",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Manufacturing",
                table: "Products",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Procurement",
                table: "PriceQuotations",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Sales",
                table: "PaymentTerms",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "CRM",
                table: "Opportunities",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "CRM",
                table: "MeetingActivities",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Inventory",
                table: "MaterialIssuePermissions",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Inventory",
                table: "MaterialIssueBatches",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Manufacturing",
                table: "ManufacturingOrders",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Manufacturing",
                table: "ManufacturingOrderItems",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Inventory",
                table: "MainGroups",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "CRM",
                table: "Leads",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "HR",
                table: "JobTypes",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "HR",
                table: "JobTitles",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "HR",
                table: "JobLevels",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "HR",
                table: "JobDepartments",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Inventory",
                table: "ItemUnits",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Inventory",
                table: "Items",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Inventory",
                table: "ItemGroups",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Inventory",
                table: "ItemBatches",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                table: "InvoicePayment",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "CRM",
                table: "FollowUpActivities",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Accounting",
                table: "FiscalYears",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "HR",
                table: "EmployeeSalaries",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Accounting",
                table: "DispensePermissions",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Inventory",
                table: "DisbursementRequests",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Accounting",
                table: "DebitNotices",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Accounting",
                table: "DailyRestrictions",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Sales",
                table: "Customers",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                table: "ContractAttachment",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "CRM",
                table: "Contacts",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "CRM",
                table: "ClientContracts",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "CRM",
                table: "Campaigns",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "CRM",
                table: "CallQueues",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "CRM",
                table: "CallLogs",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "CRM",
                table: "CallCenterSettings",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "CRM",
                table: "CallActivities",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "MasterData",
                table: "Branches",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Manufacturing",
                table: "BillOfMaterials",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Accounting",
                table: "Banks",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "HR",
                table: "AttendanceSalaries",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "HR",
                table: "Attendance",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Accounting",
                table: "AdditionNotices",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Accounting",
                table: "AccountTypes",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "CRM",
                table: "Accounts",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Accounting",
                table: "AccountingGuidances",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddForeignKey(
                name: "FK_AccountingGuidances_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "AccountingGuidances",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Accounts_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "Accounts",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AccountTypes_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "AccountTypes",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AdditionNotices_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "AdditionNotices",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Attendance_AspNetUsers_CreatedById",
                schema: "HR",
                table: "Attendance",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AttendanceSalaries_AspNetUsers_CreatedById",
                schema: "HR",
                table: "AttendanceSalaries",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Banks_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "Banks",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BillOfMaterials_AspNetUsers_CreatedById",
                schema: "Manufacturing",
                table: "BillOfMaterials",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Branches_AspNetUsers_CreatedById",
                schema: "MasterData",
                table: "Branches",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CallActivities_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "CallActivities",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CallCenterSettings_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "CallCenterSettings",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CallLogs_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "CallLogs",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CallQueues_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "CallQueues",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Campaigns_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "Campaigns",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ClientContracts_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "ClientContracts",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Contacts_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "Contacts",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ContractAttachment_AspNetUsers_CreatedById",
                table: "ContractAttachment",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "Customers",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DailyRestrictions_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "DailyRestrictions",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DebitNotices_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "DebitNotices",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DisbursementRequests_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "DisbursementRequests",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DispensePermissions_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "DispensePermissions",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeSalaries_AspNetUsers_CreatedById",
                schema: "HR",
                table: "EmployeeSalaries",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FiscalYears_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "FiscalYears",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FollowUpActivities_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "FollowUpActivities",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InvoicePayment_AspNetUsers_CreatedById",
                table: "InvoicePayment",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemBatches_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "ItemBatches",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemGroups_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "ItemGroups",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Items_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "Items",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemUnits_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "ItemUnits",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_JobDepartments_AspNetUsers_CreatedById",
                schema: "HR",
                table: "JobDepartments",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_JobLevels_AspNetUsers_CreatedById",
                schema: "HR",
                table: "JobLevels",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_JobTitles_AspNetUsers_CreatedById",
                schema: "HR",
                table: "JobTitles",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_JobTypes_AspNetUsers_CreatedById",
                schema: "HR",
                table: "JobTypes",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Leads_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "Leads",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MainGroups_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "MainGroups",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ManufacturingOrderItems_AspNetUsers_CreatedById",
                schema: "Manufacturing",
                table: "ManufacturingOrderItems",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ManufacturingOrders_AspNetUsers_CreatedById",
                schema: "Manufacturing",
                table: "ManufacturingOrders",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialIssueBatches_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "MaterialIssueBatches",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialIssuePermissions_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "MaterialIssuePermissions",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MeetingActivities_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "MeetingActivities",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Opportunities_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "Opportunities",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentTerms_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "PaymentTerms",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PriceQuotations_AspNetUsers_CreatedById",
                schema: "Procurement",
                table: "PriceQuotations",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_AspNetUsers_CreatedById",
                schema: "Manufacturing",
                table: "Products",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Projects_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "Projects",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Punishments_AspNetUsers_CreatedById",
                schema: "HR",
                table: "Punishments",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseOrders_AspNetUsers_CreatedById",
                schema: "Procurement",
                table: "PurchaseOrders",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseRequests_AspNetUsers_CreatedById",
                schema: "Procurement",
                table: "PurchaseRequests",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_QuotationItems_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "QuotationItems",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ReceiptPayment_AspNetUsers_CreatedById",
                table: "ReceiptPayment",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ReceiptPermissions_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "ReceiptPermissions",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RestrictionTypes_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "RestrictionTypes",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ReturnItems_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "ReturnItems",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SalesInvoiceItems_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "SalesInvoiceItems",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SalesInvoices_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "SalesInvoices",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SalesQuotations_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "SalesQuotations",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SalesReturns_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "SalesReturns",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Staff_AspNetUsers_CreatedById",
                schema: "HR",
                table: "Staff",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StaffAttachments_AspNetUsers_CreatedById",
                schema: "HR",
                table: "StaffAttachments",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Stores_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "Stores",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StoreTypes_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "StoreTypes",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Suppliers_AspNetUsers_CreatedById",
                schema: "Procurement",
                table: "Suppliers",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SupplyReceipts_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "SupplyReceipts",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TaskAttachments_AspNetUsers_CreatedById",
                schema: "HR",
                table: "TaskAttachments",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TaskManagements_AspNetUsers_CreatedById",
                schema: "HR",
                table: "TaskManagements",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Taxes_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "Taxes",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TicketMessages_AspNetUsers_CreatedById",
                table: "TicketMessages",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "Tickets",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Treasuries_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "Treasuries",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TreasuryMovements_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "TreasuryMovements",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AccountingGuidances_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "AccountingGuidances");

            migrationBuilder.DropForeignKey(
                name: "FK_Accounts_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "Accounts");

            migrationBuilder.DropForeignKey(
                name: "FK_AccountTypes_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "AccountTypes");

            migrationBuilder.DropForeignKey(
                name: "FK_AdditionNotices_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "AdditionNotices");

            migrationBuilder.DropForeignKey(
                name: "FK_Attendance_AspNetUsers_CreatedById",
                schema: "HR",
                table: "Attendance");

            migrationBuilder.DropForeignKey(
                name: "FK_AttendanceSalaries_AspNetUsers_CreatedById",
                schema: "HR",
                table: "AttendanceSalaries");

            migrationBuilder.DropForeignKey(
                name: "FK_Banks_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "Banks");

            migrationBuilder.DropForeignKey(
                name: "FK_BillOfMaterials_AspNetUsers_CreatedById",
                schema: "Manufacturing",
                table: "BillOfMaterials");

            migrationBuilder.DropForeignKey(
                name: "FK_Branches_AspNetUsers_CreatedById",
                schema: "MasterData",
                table: "Branches");

            migrationBuilder.DropForeignKey(
                name: "FK_CallActivities_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "CallActivities");

            migrationBuilder.DropForeignKey(
                name: "FK_CallCenterSettings_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "CallCenterSettings");

            migrationBuilder.DropForeignKey(
                name: "FK_CallLogs_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "CallLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_CallQueues_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "CallQueues");

            migrationBuilder.DropForeignKey(
                name: "FK_Campaigns_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "Campaigns");

            migrationBuilder.DropForeignKey(
                name: "FK_ClientContracts_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "ClientContracts");

            migrationBuilder.DropForeignKey(
                name: "FK_Contacts_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "Contacts");

            migrationBuilder.DropForeignKey(
                name: "FK_ContractAttachment_AspNetUsers_CreatedById",
                table: "ContractAttachment");

            migrationBuilder.DropForeignKey(
                name: "FK_Customers_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "Customers");

            migrationBuilder.DropForeignKey(
                name: "FK_DailyRestrictions_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "DailyRestrictions");

            migrationBuilder.DropForeignKey(
                name: "FK_DebitNotices_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "DebitNotices");

            migrationBuilder.DropForeignKey(
                name: "FK_DisbursementRequests_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "DisbursementRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_DispensePermissions_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "DispensePermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeSalaries_AspNetUsers_CreatedById",
                schema: "HR",
                table: "EmployeeSalaries");

            migrationBuilder.DropForeignKey(
                name: "FK_FiscalYears_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "FiscalYears");

            migrationBuilder.DropForeignKey(
                name: "FK_FollowUpActivities_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "FollowUpActivities");

            migrationBuilder.DropForeignKey(
                name: "FK_InvoicePayment_AspNetUsers_CreatedById",
                table: "InvoicePayment");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemBatches_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "ItemBatches");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemGroups_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "ItemGroups");

            migrationBuilder.DropForeignKey(
                name: "FK_Items_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "Items");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemUnits_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "ItemUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_JobDepartments_AspNetUsers_CreatedById",
                schema: "HR",
                table: "JobDepartments");

            migrationBuilder.DropForeignKey(
                name: "FK_JobLevels_AspNetUsers_CreatedById",
                schema: "HR",
                table: "JobLevels");

            migrationBuilder.DropForeignKey(
                name: "FK_JobTitles_AspNetUsers_CreatedById",
                schema: "HR",
                table: "JobTitles");

            migrationBuilder.DropForeignKey(
                name: "FK_JobTypes_AspNetUsers_CreatedById",
                schema: "HR",
                table: "JobTypes");

            migrationBuilder.DropForeignKey(
                name: "FK_Leads_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "Leads");

            migrationBuilder.DropForeignKey(
                name: "FK_MainGroups_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "MainGroups");

            migrationBuilder.DropForeignKey(
                name: "FK_ManufacturingOrderItems_AspNetUsers_CreatedById",
                schema: "Manufacturing",
                table: "ManufacturingOrderItems");

            migrationBuilder.DropForeignKey(
                name: "FK_ManufacturingOrders_AspNetUsers_CreatedById",
                schema: "Manufacturing",
                table: "ManufacturingOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialIssueBatches_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "MaterialIssueBatches");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialIssuePermissions_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "MaterialIssuePermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_MeetingActivities_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "MeetingActivities");

            migrationBuilder.DropForeignKey(
                name: "FK_Opportunities_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "Opportunities");

            migrationBuilder.DropForeignKey(
                name: "FK_PaymentTerms_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "PaymentTerms");

            migrationBuilder.DropForeignKey(
                name: "FK_PriceQuotations_AspNetUsers_CreatedById",
                schema: "Procurement",
                table: "PriceQuotations");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_AspNetUsers_CreatedById",
                schema: "Manufacturing",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Projects_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "Projects");

            migrationBuilder.DropForeignKey(
                name: "FK_Punishments_AspNetUsers_CreatedById",
                schema: "HR",
                table: "Punishments");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseOrders_AspNetUsers_CreatedById",
                schema: "Procurement",
                table: "PurchaseOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseRequests_AspNetUsers_CreatedById",
                schema: "Procurement",
                table: "PurchaseRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_QuotationItems_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "QuotationItems");

            //migrationBuilder.DropForeignKey(
            //    name: "FK_ReceiptPayment_AspNetUsers_CreatedById",
            //    table: "ReceiptPayment");

            migrationBuilder.DropForeignKey(
                name: "FK_ReceiptPermissions_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "ReceiptPermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_RestrictionTypes_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "RestrictionTypes");

            migrationBuilder.DropForeignKey(
                name: "FK_ReturnItems_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "ReturnItems");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoiceItems_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "SalesInvoiceItems");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoices_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "SalesInvoices");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesQuotations_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "SalesQuotations");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesReturns_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "SalesReturns");

            migrationBuilder.DropForeignKey(
                name: "FK_Staff_AspNetUsers_CreatedById",
                schema: "HR",
                table: "Staff");

            migrationBuilder.DropForeignKey(
                name: "FK_StaffAttachments_AspNetUsers_CreatedById",
                schema: "HR",
                table: "StaffAttachments");

            migrationBuilder.DropForeignKey(
                name: "FK_Stores_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "Stores");

            migrationBuilder.DropForeignKey(
                name: "FK_StoreTypes_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "StoreTypes");

            migrationBuilder.DropForeignKey(
                name: "FK_Suppliers_AspNetUsers_CreatedById",
                schema: "Procurement",
                table: "Suppliers");

            migrationBuilder.DropForeignKey(
                name: "FK_SupplyReceipts_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "SupplyReceipts");

            migrationBuilder.DropForeignKey(
                name: "FK_TaskAttachments_AspNetUsers_CreatedById",
                schema: "HR",
                table: "TaskAttachments");

            migrationBuilder.DropForeignKey(
                name: "FK_TaskManagements_AspNetUsers_CreatedById",
                schema: "HR",
                table: "TaskManagements");

            migrationBuilder.DropForeignKey(
                name: "FK_Taxes_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "Taxes");

            migrationBuilder.DropForeignKey(
                name: "FK_TicketMessages_AspNetUsers_CreatedById",
                table: "TicketMessages");

            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "Tickets");

            migrationBuilder.DropForeignKey(
                name: "FK_Treasuries_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "Treasuries");

            migrationBuilder.DropForeignKey(
                name: "FK_TreasuryMovements_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "TreasuryMovements");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Accounting",
                table: "TreasuryMovements",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Accounting",
                table: "Treasuries",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "CRM",
                table: "Tickets",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                table: "TicketMessages",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Sales",
                table: "Taxes",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "HR",
                table: "TaskManagements",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "HR",
                table: "TaskAttachments",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Accounting",
                table: "SupplyReceipts",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Procurement",
                table: "Suppliers",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Inventory",
                table: "StoreTypes",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Inventory",
                table: "Stores",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "HR",
                table: "StaffAttachments",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "HR",
                table: "Staff",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Sales",
                table: "SalesReturns",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Sales",
                table: "SalesQuotations",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Sales",
                table: "SalesInvoices",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Sales",
                table: "SalesInvoiceItems",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Sales",
                table: "ReturnItems",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Accounting",
                table: "RestrictionTypes",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Inventory",
                table: "ReceiptPermissions",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                table: "ReceiptPayment",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Sales",
                table: "QuotationItems",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Procurement",
                table: "PurchaseRequests",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Procurement",
                table: "PurchaseOrders",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "HR",
                table: "Punishments",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Sales",
                table: "Projects",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Manufacturing",
                table: "Products",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Procurement",
                table: "PriceQuotations",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Sales",
                table: "PaymentTerms",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "CRM",
                table: "Opportunities",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "CRM",
                table: "MeetingActivities",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Inventory",
                table: "MaterialIssuePermissions",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Inventory",
                table: "MaterialIssueBatches",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Manufacturing",
                table: "ManufacturingOrders",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Manufacturing",
                table: "ManufacturingOrderItems",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Inventory",
                table: "MainGroups",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "CRM",
                table: "Leads",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "HR",
                table: "JobTypes",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "HR",
                table: "JobTitles",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "HR",
                table: "JobLevels",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "HR",
                table: "JobDepartments",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Inventory",
                table: "ItemUnits",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Inventory",
                table: "Items",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Inventory",
                table: "ItemGroups",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Inventory",
                table: "ItemBatches",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                table: "InvoicePayment",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "CRM",
                table: "FollowUpActivities",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Accounting",
                table: "FiscalYears",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "HR",
                table: "EmployeeSalaries",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Accounting",
                table: "DispensePermissions",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Inventory",
                table: "DisbursementRequests",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Accounting",
                table: "DebitNotices",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Accounting",
                table: "DailyRestrictions",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Sales",
                table: "Customers",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                table: "ContractAttachment",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "CRM",
                table: "Contacts",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "CRM",
                table: "ClientContracts",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "CRM",
                table: "Campaigns",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "CRM",
                table: "CallQueues",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "CRM",
                table: "CallLogs",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "CRM",
                table: "CallCenterSettings",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "CRM",
                table: "CallActivities",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "MasterData",
                table: "Branches",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Manufacturing",
                table: "BillOfMaterials",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Accounting",
                table: "Banks",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "HR",
                table: "AttendanceSalaries",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "HR",
                table: "Attendance",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Accounting",
                table: "AdditionNotices",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Accounting",
                table: "AccountTypes",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "CRM",
                table: "Accounts",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedById",
                schema: "Accounting",
                table: "AccountingGuidances",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AccountingGuidances_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "AccountingGuidances",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Accounts_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "Accounts",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AccountTypes_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "AccountTypes",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AdditionNotices_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "AdditionNotices",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Attendance_AspNetUsers_CreatedById",
                schema: "HR",
                table: "Attendance",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AttendanceSalaries_AspNetUsers_CreatedById",
                schema: "HR",
                table: "AttendanceSalaries",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Banks_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "Banks",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BillOfMaterials_AspNetUsers_CreatedById",
                schema: "Manufacturing",
                table: "BillOfMaterials",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Branches_AspNetUsers_CreatedById",
                schema: "MasterData",
                table: "Branches",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CallActivities_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "CallActivities",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CallCenterSettings_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "CallCenterSettings",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CallLogs_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "CallLogs",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CallQueues_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "CallQueues",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Campaigns_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "Campaigns",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ClientContracts_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "ClientContracts",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Contacts_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "Contacts",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ContractAttachment_AspNetUsers_CreatedById",
                table: "ContractAttachment",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "Customers",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DailyRestrictions_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "DailyRestrictions",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DebitNotices_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "DebitNotices",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DisbursementRequests_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "DisbursementRequests",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DispensePermissions_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "DispensePermissions",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeSalaries_AspNetUsers_CreatedById",
                schema: "HR",
                table: "EmployeeSalaries",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FiscalYears_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "FiscalYears",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FollowUpActivities_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "FollowUpActivities",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InvoicePayment_AspNetUsers_CreatedById",
                table: "InvoicePayment",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemBatches_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "ItemBatches",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemGroups_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "ItemGroups",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Items_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "Items",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemUnits_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "ItemUnits",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JobDepartments_AspNetUsers_CreatedById",
                schema: "HR",
                table: "JobDepartments",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JobLevels_AspNetUsers_CreatedById",
                schema: "HR",
                table: "JobLevels",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JobTitles_AspNetUsers_CreatedById",
                schema: "HR",
                table: "JobTitles",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JobTypes_AspNetUsers_CreatedById",
                schema: "HR",
                table: "JobTypes",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Leads_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "Leads",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MainGroups_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "MainGroups",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ManufacturingOrderItems_AspNetUsers_CreatedById",
                schema: "Manufacturing",
                table: "ManufacturingOrderItems",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ManufacturingOrders_AspNetUsers_CreatedById",
                schema: "Manufacturing",
                table: "ManufacturingOrders",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialIssueBatches_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "MaterialIssueBatches",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialIssuePermissions_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "MaterialIssuePermissions",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MeetingActivities_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "MeetingActivities",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Opportunities_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "Opportunities",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentTerms_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "PaymentTerms",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PriceQuotations_AspNetUsers_CreatedById",
                schema: "Procurement",
                table: "PriceQuotations",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Products_AspNetUsers_CreatedById",
                schema: "Manufacturing",
                table: "Products",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Projects_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "Projects",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Punishments_AspNetUsers_CreatedById",
                schema: "HR",
                table: "Punishments",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseOrders_AspNetUsers_CreatedById",
                schema: "Procurement",
                table: "PurchaseOrders",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseRequests_AspNetUsers_CreatedById",
                schema: "Procurement",
                table: "PurchaseRequests",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_QuotationItems_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "QuotationItems",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            //migrationBuilder.AddForeignKey(
            //    name: "FK_ReceiptPayment_AspNetUsers_CreatedById",
            //    table: "ReceiptPayment",
            //    column: "CreatedById",
            //    principalTable: "AspNetUsers",
            //    principalColumn: "Id",
            //    onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ReceiptPermissions_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "ReceiptPermissions",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RestrictionTypes_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "RestrictionTypes",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ReturnItems_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "ReturnItems",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SalesInvoiceItems_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "SalesInvoiceItems",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SalesInvoices_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "SalesInvoices",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SalesQuotations_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "SalesQuotations",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SalesReturns_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "SalesReturns",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Staff_AspNetUsers_CreatedById",
                schema: "HR",
                table: "Staff",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StaffAttachments_AspNetUsers_CreatedById",
                schema: "HR",
                table: "StaffAttachments",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Stores_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "Stores",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StoreTypes_AspNetUsers_CreatedById",
                schema: "Inventory",
                table: "StoreTypes",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Suppliers_AspNetUsers_CreatedById",
                schema: "Procurement",
                table: "Suppliers",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SupplyReceipts_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "SupplyReceipts",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TaskAttachments_AspNetUsers_CreatedById",
                schema: "HR",
                table: "TaskAttachments",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TaskManagements_AspNetUsers_CreatedById",
                schema: "HR",
                table: "TaskManagements",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Taxes_AspNetUsers_CreatedById",
                schema: "Sales",
                table: "Taxes",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TicketMessages_AspNetUsers_CreatedById",
                table: "TicketMessages",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_AspNetUsers_CreatedById",
                schema: "CRM",
                table: "Tickets",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Treasuries_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "Treasuries",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TreasuryMovements_AspNetUsers_CreatedById",
                schema: "Accounting",
                table: "TreasuryMovements",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
