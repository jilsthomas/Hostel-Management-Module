using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HModule.Migrations
{
    /// <inheritdoc />
    public partial class AddFamilyHostelEnhancements : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PromotionDemotionRequests_FMUsers_FMUserId",
                table: "PromotionDemotionRequests");

            migrationBuilder.DropIndex(
                name: "IX_PromotionDemotionRequests_FMUserId",
                table: "PromotionDemotionRequests");

            migrationBuilder.DropColumn(
                name: "FMUserId",
                table: "PromotionDemotionRequests");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "PromotionDemotionRequests");

            migrationBuilder.DropColumn(
                name: "RequestedAt",
                table: "PromotionDemotionRequests");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "PromotionDemotionRequests",
                newName: "RequestDate");

            migrationBuilder.RenameColumn(
                name: "RentAmount",
                table: "FamilyHostelAssignments",
                newName: "EmployeeContribution");

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "PromotionDemotionRequests",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "RequestedDesignation",
                table: "PromotionDemotionRequests",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "CurrentDesignation",
                table: "PromotionDemotionRequests",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "AdminComment",
                table: "PromotionDemotionRequests",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Comment",
                table: "PromotionDemotionRequests",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "PromotionDemotionRequests",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<byte[]>(
                name: "ProfilePicture",
                table: "HMUsers",
                type: "varbinary(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "OwnerContactNumber",
                table: "FamilyHostels",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ContractEndDate",
                table: "FamilyHostels",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<byte[]>(
                name: "ContractDocument",
                table: "FamilyHostels",
                type: "varbinary(max)",
                nullable: false,
                defaultValue: new byte[0],
                oldClrType: typeof(byte[]),
                oldType: "varbinary(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "RentAmount",
                table: "FamilyHostels",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "FamilyMonthlyStatuses",
                columns: table => new
                {
                    StatusId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    HostelId = table.Column<int>(type: "int", nullable: false),
                    MonthYear = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FamilyMonthlyStatuses", x => x.StatusId);
                    table.ForeignKey(
                        name: "FK_FamilyMonthlyStatuses_FamilyHostels_HostelId",
                        column: x => x.HostelId,
                        principalTable: "FamilyHostels",
                        principalColumn: "HostelId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FamilyMonthlyStatuses_HMUsers_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "HMUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PromotionDemotionRequests_UserId",
                table: "PromotionDemotionRequests",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_FamilyMonthlyStatuses_EmployeeId",
                table: "FamilyMonthlyStatuses",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_FamilyMonthlyStatuses_HostelId",
                table: "FamilyMonthlyStatuses",
                column: "HostelId");

            migrationBuilder.AddForeignKey(
                name: "FK_PromotionDemotionRequests_HMUsers_UserId",
                table: "PromotionDemotionRequests",
                column: "UserId",
                principalTable: "HMUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PromotionDemotionRequests_HMUsers_UserId",
                table: "PromotionDemotionRequests");

            migrationBuilder.DropTable(
                name: "FamilyMonthlyStatuses");

            migrationBuilder.DropIndex(
                name: "IX_PromotionDemotionRequests_UserId",
                table: "PromotionDemotionRequests");

            migrationBuilder.DropColumn(
                name: "Comment",
                table: "PromotionDemotionRequests");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "PromotionDemotionRequests");

            migrationBuilder.DropColumn(
                name: "ProfilePicture",
                table: "HMUsers");

            migrationBuilder.DropColumn(
                name: "RentAmount",
                table: "FamilyHostels");

            migrationBuilder.RenameColumn(
                name: "RequestDate",
                table: "PromotionDemotionRequests",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "EmployeeContribution",
                table: "FamilyHostelAssignments",
                newName: "RentAmount");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "PromotionDemotionRequests",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "RequestedDesignation",
                table: "PromotionDemotionRequests",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "CurrentDesignation",
                table: "PromotionDemotionRequests",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "AdminComment",
                table: "PromotionDemotionRequests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FMUserId",
                table: "PromotionDemotionRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "PromotionDemotionRequests",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "RequestedAt",
                table: "PromotionDemotionRequests",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<string>(
                name: "OwnerContactNumber",
                table: "FamilyHostels",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ContractEndDate",
                table: "FamilyHostels",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<byte[]>(
                name: "ContractDocument",
                table: "FamilyHostels",
                type: "varbinary(max)",
                nullable: true,
                oldClrType: typeof(byte[]),
                oldType: "varbinary(max)");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionDemotionRequests_FMUserId",
                table: "PromotionDemotionRequests",
                column: "FMUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_PromotionDemotionRequests_FMUsers_FMUserId",
                table: "PromotionDemotionRequests",
                column: "FMUserId",
                principalTable: "FMUsers",
                principalColumn: "Id");
        }
    }
}
