using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mogaERP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class vacationInherentBase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "HR",
                table: "Vacations");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                schema: "HR",
                table: "Vacations");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                schema: "HR",
                table: "Vacations");

            migrationBuilder.RenameColumn(
                name: "ModifiedDate",
                schema: "HR",
                table: "Vacations",
                newName: "UpdatedOn");

            migrationBuilder.AlterColumn<string>(
                name: "Notes",
                schema: "HR",
                table: "Vacations",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedById",
                schema: "HR",
                table: "Vacations",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                schema: "HR",
                table: "Vacations",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Id",
                schema: "HR",
                table: "Vacations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                schema: "HR",
                table: "Vacations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedById",
                schema: "HR",
                table: "Vacations",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Vacations_CreatedById",
                schema: "HR",
                table: "Vacations",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Vacations_UpdatedById",
                schema: "HR",
                table: "Vacations",
                column: "UpdatedById");

            migrationBuilder.AddForeignKey(
                name: "FK_Vacations_AspNetUsers_CreatedById",
                schema: "HR",
                table: "Vacations",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Vacations_AspNetUsers_UpdatedById",
                schema: "HR",
                table: "Vacations",
                column: "UpdatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Vacations_AspNetUsers_CreatedById",
                schema: "HR",
                table: "Vacations");

            migrationBuilder.DropForeignKey(
                name: "FK_Vacations_AspNetUsers_UpdatedById",
                schema: "HR",
                table: "Vacations");

            migrationBuilder.DropIndex(
                name: "IX_Vacations_CreatedById",
                schema: "HR",
                table: "Vacations");

            migrationBuilder.DropIndex(
                name: "IX_Vacations_UpdatedById",
                schema: "HR",
                table: "Vacations");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                schema: "HR",
                table: "Vacations");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                schema: "HR",
                table: "Vacations");

            migrationBuilder.DropColumn(
                name: "Id",
                schema: "HR",
                table: "Vacations");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                schema: "HR",
                table: "Vacations");

            migrationBuilder.DropColumn(
                name: "UpdatedById",
                schema: "HR",
                table: "Vacations");

            migrationBuilder.RenameColumn(
                name: "UpdatedOn",
                schema: "HR",
                table: "Vacations",
                newName: "ModifiedDate");

            migrationBuilder.AlterColumn<string>(
                name: "Notes",
                schema: "HR",
                table: "Vacations",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "HR",
                table: "Vacations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                schema: "HR",
                table: "Vacations",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                schema: "HR",
                table: "Vacations",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
