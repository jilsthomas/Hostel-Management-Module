using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HModule.Migrations
{
    /// <inheritdoc />
    public partial class MakeContractDocumentNullable : Migration
    {
        /// <inheritdoc />sue
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<byte[]>(
                name: "ContractDocument",
                table: "FamilyHostels",
                type: "varbinary(max)",
                nullable: true,
                oldClrType: typeof(byte[]),
                oldType: "varbinary(max)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<byte[]>(
                name: "ContractDocument",
                table: "FamilyHostels",
                type: "varbinary(max)",
                nullable: false,
                defaultValue: new byte[0],
                oldClrType: typeof(byte[]),
                oldType: "varbinary(max)",
                oldNullable: true);
        }
    }
}
