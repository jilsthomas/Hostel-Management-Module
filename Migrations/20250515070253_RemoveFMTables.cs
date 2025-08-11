using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HModule.Migrations
{
    /// <inheritdoc />
    public partial class RemoveFMTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FMAssignments");

            migrationBuilder.DropTable(
                name: "FMContractHistories");

            migrationBuilder.DropTable(
                name: "FMMonthlyStatuses");

            migrationBuilder.DropTable(
                name: "FMHostels");

            migrationBuilder.DropTable(
                name: "FMUsers");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FMHostels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContentType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContractDocument = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    ContractEndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ContractStartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DocumentName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OwnerContactNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RentAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FMHostels", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FMUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Designation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    IsMarried = table.Column<bool>(type: "bit", nullable: false),
                    SlabAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SpouseEmployeeId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FMUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FMUsers_HMUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "HMUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "FMContractHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FMHostelId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FMContractHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FMContractHistories_FMHostels_FMHostelId",
                        column: x => x.FMHostelId,
                        principalTable: "FMHostels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FMAssignments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FMHostelId = table.Column<int>(type: "int", nullable: false),
                    FMUserId = table.Column<int>(type: "int", nullable: false),
                    CompanyContribution = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EmployeeContribution = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    RentAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FMAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FMAssignments_FMHostels_FMHostelId",
                        column: x => x.FMHostelId,
                        principalTable: "FMHostels",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FMAssignments_FMUsers_FMUserId",
                        column: x => x.FMUserId,
                        principalTable: "FMUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "FMMonthlyStatuses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FMHostelId = table.Column<int>(type: "int", nullable: false),
                    FMUserId = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    MonthYear = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FMMonthlyStatuses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FMMonthlyStatuses_FMHostels_FMHostelId",
                        column: x => x.FMHostelId,
                        principalTable: "FMHostels",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FMMonthlyStatuses_FMUsers_FMUserId",
                        column: x => x.FMUserId,
                        principalTable: "FMUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_FMAssignments_FMHostelId",
                table: "FMAssignments",
                column: "FMHostelId");

            migrationBuilder.CreateIndex(
                name: "IX_FMAssignments_FMUserId",
                table: "FMAssignments",
                column: "FMUserId");

            migrationBuilder.CreateIndex(
                name: "IX_FMContractHistories_FMHostelId",
                table: "FMContractHistories",
                column: "FMHostelId");

            migrationBuilder.CreateIndex(
                name: "IX_FMMonthlyStatuses_FMHostelId",
                table: "FMMonthlyStatuses",
                column: "FMHostelId");

            migrationBuilder.CreateIndex(
                name: "IX_FMMonthlyStatuses_FMUserId",
                table: "FMMonthlyStatuses",
                column: "FMUserId");

            migrationBuilder.CreateIndex(
                name: "IX_FMUsers_UserId",
                table: "FMUsers",
                column: "UserId");
        }
    }
}
