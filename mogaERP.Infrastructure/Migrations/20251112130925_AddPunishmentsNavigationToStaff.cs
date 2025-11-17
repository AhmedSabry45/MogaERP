using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mogaERP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPunishmentsNavigationToStaff : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "StaffId1",
                schema: "HR",
                table: "Punishments",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Punishments_StaffId1",
                schema: "HR",
                table: "Punishments",
                column: "StaffId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Punishments_Staff_StaffId1",
                schema: "HR",
                table: "Punishments",
                column: "StaffId1",
                principalSchema: "HR",
                principalTable: "Staff",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Punishments_Staff_StaffId1",
                schema: "HR",
                table: "Punishments");

            migrationBuilder.DropIndex(
                name: "IX_Punishments_StaffId1",
                schema: "HR",
                table: "Punishments");

            migrationBuilder.DropColumn(
                name: "StaffId1",
                schema: "HR",
                table: "Punishments");
        }
    }
}
