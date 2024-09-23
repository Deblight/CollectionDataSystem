using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InfrastructureLogSystem.Migrations
{
    /// <inheritdoc />
    public partial class RenameTypeToErrorCodeAndChangeCategoryType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Type",
                table: "Logs",
                newName: "ErrorCode");

            migrationBuilder.AlterColumn<int>(
                name: "Category",
                table: "Logs",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ErrorCode",
                table: "Logs",
                newName: "Type");

            migrationBuilder.AlterColumn<string>(
                name: "Category",
                table: "Logs",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");
        }
    }
}
