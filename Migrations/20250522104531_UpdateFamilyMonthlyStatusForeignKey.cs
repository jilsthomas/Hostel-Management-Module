using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HModule.Migrations
{
    /// <inheritdoc />
    public partial class UpdateFamilyMonthlyStatusForeignKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FamilyMonthlyStatuses_FamilyHostels_HostelId",
                table: "FamilyMonthlyStatuses");

            migrationBuilder.RenameColumn(
                name: "HostelId",
                table: "FamilyMonthlyStatuses",
                newName: "FamilyHostelId");

            migrationBuilder.RenameIndex(
                name: "IX_FamilyMonthlyStatuses_HostelId",
                table: "FamilyMonthlyStatuses",
                newName: "IX_FamilyMonthlyStatuses_FamilyHostelId");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "FamilyMonthlyStatuses",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "MonthYear",
                table: "FamilyMonthlyStatuses",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(7)",
                oldMaxLength: 7);

            migrationBuilder.AddForeignKey(
                name: "FK_FamilyMonthlyStatuses_FamilyHostels_FamilyHostelId",
                table: "FamilyMonthlyStatuses",
                column: "FamilyHostelId",
                principalTable: "FamilyHostels",
                principalColumn: "HostelId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FamilyMonthlyStatuses_FamilyHostels_FamilyHostelId",
                table: "FamilyMonthlyStatuses");

            migrationBuilder.RenameColumn(
                name: "FamilyHostelId",
                table: "FamilyMonthlyStatuses",
                newName: "HostelId");

            migrationBuilder.RenameIndex(
                name: "IX_FamilyMonthlyStatuses_FamilyHostelId",
                table: "FamilyMonthlyStatuses",
                newName: "IX_FamilyMonthlyStatuses_HostelId");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "FamilyMonthlyStatuses",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "MonthYear",
                table: "FamilyMonthlyStatuses",
                type: "nvarchar(7)",
                maxLength: 7,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddForeignKey(
                name: "FK_FamilyMonthlyStatuses_FamilyHostels_HostelId",
                table: "FamilyMonthlyStatuses",
                column: "HostelId",
                principalTable: "FamilyHostels",
                principalColumn: "HostelId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
