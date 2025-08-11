using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HModule.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Designations",
                columns: table => new
                {
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SlabAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsAboveManager = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Designations", x => x.Name);
                });

            migrationBuilder.CreateTable(
                name: "FamilyHostels",
                columns: table => new
                {
                    HostelId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ContractStartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ContractEndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ContractDocument = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    OwnerContactNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FamilyHostels", x => x.HostelId);
                });

            migrationBuilder.CreateTable(
                name: "FMHostels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RentAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ContractStartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ContractEndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ContractDocument = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    DocumentName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContentType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OwnerContactNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FMHostels", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HMHostels",
                columns: table => new
                {
                    HostelId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TotalBeds = table.Column<int>(type: "int", nullable: false),
                    Gender = table.Column<int>(type: "int", nullable: false),
                    ContractStartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ContractEndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ContractDocument = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    DocumentName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContentType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OwnerContactNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HMHostels", x => x.HostelId);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HMUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    EmployeeId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Gender = table.Column<int>(type: "int", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Department = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    ProfilePicture = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    SpouseEmployeeId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Designation = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsMarried = table.Column<bool>(type: "bit", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HMUsers", x => x.Id);
                    table.UniqueConstraint("AK_HMUsers_EmployeeId", x => x.EmployeeId);
                    table.ForeignKey(
                        name: "FK_HMUsers_Designations_Designation",
                        column: x => x.Designation,
                        principalTable: "Designations",
                        principalColumn: "Name");
                    table.ForeignKey(
                        name: "FK_HMUsers_HMUsers_SpouseEmployeeId",
                        column: x => x.SpouseEmployeeId,
                        principalTable: "HMUsers",
                        principalColumn: "EmployeeId");
                });

            migrationBuilder.CreateTable(
                name: "ContractHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HostelId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContractHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContractHistories_FamilyHostels_HostelId",
                        column: x => x.HostelId,
                        principalTable: "FamilyHostels",
                        principalColumn: "HostelId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FMContractHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FMHostelId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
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
                name: "HostelContractHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HostelId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HostelContractHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HostelContractHistories_HMHostels_HostelId",
                        column: x => x.HostelId,
                        principalTable: "HMHostels",
                        principalColumn: "HostelId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_HMUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "HMUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_HMUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "HMUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_HMUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "HMUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_HMUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "HMUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FamilyHostelAssignments",
                columns: table => new
                {
                    AssignmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    HostelId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RentAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SlabAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FamilyHostelAssignments", x => x.AssignmentId);
                    table.ForeignKey(
                        name: "FK_FamilyHostelAssignments_FamilyHostels_HostelId",
                        column: x => x.HostelId,
                        principalTable: "FamilyHostels",
                        principalColumn: "HostelId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FamilyHostelAssignments_HMUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "HMUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FMUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Designation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsMarried = table.Column<bool>(type: "bit", nullable: false),
                    SpouseEmployeeId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SlabAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                name: "HMAssignments",
                columns: table => new
                {
                    AssignmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    HostelId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HMAssignments", x => x.AssignmentId);
                    table.ForeignKey(
                        name: "FK_HMAssignments_HMHostels_HostelId",
                        column: x => x.HostelId,
                        principalTable: "HMHostels",
                        principalColumn: "HostelId");
                    table.ForeignKey(
                        name: "FK_HMAssignments_HMUsers_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "HMUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "HMHostelChangeRequests",
                columns: table => new
                {
                    RequestId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CurrentHostelId = table.Column<int>(type: "int", nullable: false),
                    RequestedHostelId = table.Column<int>(type: "int", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AdminComment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HMHostelChangeRequests", x => x.RequestId);
                    table.ForeignKey(
                        name: "FK_HMHostelChangeRequests_HMHostels_CurrentHostelId",
                        column: x => x.CurrentHostelId,
                        principalTable: "HMHostels",
                        principalColumn: "HostelId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HMHostelChangeRequests_HMHostels_RequestedHostelId",
                        column: x => x.RequestedHostelId,
                        principalTable: "HMHostels",
                        principalColumn: "HostelId");
                    table.ForeignKey(
                        name: "FK_HMHostelChangeRequests_HMUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "HMUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "HMMaintenanceRequests",
                columns: table => new
                {
                    MaintenanceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    HostelId = table.Column<int>(type: "int", nullable: false),
                    IssueType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RequestDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ResolutionStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AdminComment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ResolvedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HMMaintenanceRequests", x => x.MaintenanceId);
                    table.ForeignKey(
                        name: "FK_HMMaintenanceRequests_HMHostels_HostelId",
                        column: x => x.HostelId,
                        principalTable: "HMHostels",
                        principalColumn: "HostelId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HMMaintenanceRequests_HMUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "HMUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "HMMonthlyStatuses",
                columns: table => new
                {
                    StatusId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    HostelId = table.Column<int>(type: "int", nullable: false),
                    MonthYear = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HMMonthlyStatuses", x => x.StatusId);
                    table.ForeignKey(
                        name: "FK_HMMonthlyStatuses_HMHostels_HostelId",
                        column: x => x.HostelId,
                        principalTable: "HMHostels",
                        principalColumn: "HostelId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HMMonthlyStatuses_HMUsers_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "HMUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "HMNotifications",
                columns: table => new
                {
                    NotificationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HMNotifications", x => x.NotificationId);
                    table.ForeignKey(
                        name: "FK_HMNotifications_HMUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "HMUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "FMAssignments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FMUserId = table.Column<int>(type: "int", nullable: false),
                    FMHostelId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RentAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CompanyContribution = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EmployeeContribution = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    FMUserId = table.Column<int>(type: "int", nullable: false),
                    FMHostelId = table.Column<int>(type: "int", nullable: false),
                    MonthYear = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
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

            migrationBuilder.CreateTable(
                name: "PromotionDemotionRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FMUserId = table.Column<int>(type: "int", nullable: false),
                    CurrentDesignation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RequestedDesignation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AdminComment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RequestedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PromotionDemotionRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PromotionDemotionRequests_FMUsers_FMUserId",
                        column: x => x.FMUserId,
                        principalTable: "FMUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "Designations",
                columns: new[] { "Name", "IsAboveManager", "SlabAmount" },
                values: new object[,]
                {
                    { "AGM", true, 10000m },
                    { "CEO", true, 20000m },
                    { "CGM", true, 18000m },
                    { "CM", true, 10000m },
                    { "Deputy Manager", false, 5000m },
                    { "DGM", true, 15000m },
                    { "EVP", true, 20000m },
                    { "GM", true, 18000m },
                    { "JGM", true, 15000m },
                    { "Junior Assistant", false, 5000m },
                    { "Junior Officer", false, 5000m },
                    { "Manager", true, 5000m },
                    { "Senior Assistant", false, 5000m },
                    { "SGM", true, 18000m },
                    { "SM", true, 6000m },
                    { "SR.AGM", true, 15000m },
                    { "SR.DGM", true, 15000m },
                    { "SVP", true, 20000m },
                    { "VP", true, 18000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractHistories_HostelId",
                table: "ContractHistories",
                column: "HostelId");

            migrationBuilder.CreateIndex(
                name: "IX_FamilyHostelAssignments_HostelId",
                table: "FamilyHostelAssignments",
                column: "HostelId");

            migrationBuilder.CreateIndex(
                name: "IX_FamilyHostelAssignments_UserId",
                table: "FamilyHostelAssignments",
                column: "UserId");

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

            migrationBuilder.CreateIndex(
                name: "IX_HMAssignments_EmployeeId",
                table: "HMAssignments",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_HMAssignments_HostelId",
                table: "HMAssignments",
                column: "HostelId");

            migrationBuilder.CreateIndex(
                name: "IX_HMHostelChangeRequests_CurrentHostelId",
                table: "HMHostelChangeRequests",
                column: "CurrentHostelId");

            migrationBuilder.CreateIndex(
                name: "IX_HMHostelChangeRequests_RequestedHostelId",
                table: "HMHostelChangeRequests",
                column: "RequestedHostelId");

            migrationBuilder.CreateIndex(
                name: "IX_HMHostelChangeRequests_UserId",
                table: "HMHostelChangeRequests",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_HMMaintenanceRequests_HostelId",
                table: "HMMaintenanceRequests",
                column: "HostelId");

            migrationBuilder.CreateIndex(
                name: "IX_HMMaintenanceRequests_UserId",
                table: "HMMaintenanceRequests",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_HMMonthlyStatuses_EmployeeId",
                table: "HMMonthlyStatuses",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_HMMonthlyStatuses_HostelId",
                table: "HMMonthlyStatuses",
                column: "HostelId");

            migrationBuilder.CreateIndex(
                name: "IX_HMNotifications_UserId",
                table: "HMNotifications",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "HMUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_HMUsers_Designation",
                table: "HMUsers",
                column: "Designation");

            migrationBuilder.CreateIndex(
                name: "IX_HMUsers_EmployeeId",
                table: "HMUsers",
                column: "EmployeeId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HMUsers_SpouseEmployeeId",
                table: "HMUsers",
                column: "SpouseEmployeeId");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "HMUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_HostelContractHistories_HostelId",
                table: "HostelContractHistories",
                column: "HostelId");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionDemotionRequests_FMUserId",
                table: "PromotionDemotionRequests",
                column: "FMUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "ContractHistories");

            migrationBuilder.DropTable(
                name: "FamilyHostelAssignments");

            migrationBuilder.DropTable(
                name: "FMAssignments");

            migrationBuilder.DropTable(
                name: "FMContractHistories");

            migrationBuilder.DropTable(
                name: "FMMonthlyStatuses");

            migrationBuilder.DropTable(
                name: "HMAssignments");

            migrationBuilder.DropTable(
                name: "HMHostelChangeRequests");

            migrationBuilder.DropTable(
                name: "HMMaintenanceRequests");

            migrationBuilder.DropTable(
                name: "HMMonthlyStatuses");

            migrationBuilder.DropTable(
                name: "HMNotifications");

            migrationBuilder.DropTable(
                name: "HostelContractHistories");

            migrationBuilder.DropTable(
                name: "PromotionDemotionRequests");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "FamilyHostels");

            migrationBuilder.DropTable(
                name: "FMHostels");

            migrationBuilder.DropTable(
                name: "HMHostels");

            migrationBuilder.DropTable(
                name: "FMUsers");

            migrationBuilder.DropTable(
                name: "HMUsers");

            migrationBuilder.DropTable(
                name: "Designations");
        }
    }
}
