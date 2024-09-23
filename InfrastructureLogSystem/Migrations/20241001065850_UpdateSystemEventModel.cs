using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InfrastructureLogSystem.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSystemEventModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Category",
                table: "SystemEvents");

            migrationBuilder.RenameColumn(
                name: "EventSource",
                table: "SystemEvents",
                newName: "Source");

            migrationBuilder.RenameColumn(
                name: "ErrorCode",
                table: "SystemEvents",
                newName: "Type");

            migrationBuilder.RenameColumn(
                name: "Desciption",
                table: "SystemEvents",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "CompanyId",
                table: "SystemEvents",
                newName: "ReferenceId");

            migrationBuilder.AddColumn<string>(
                name: "CollectionApiEndpoint",
                table: "SystemConnectors",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CollectionApiEndpoint",
                table: "SystemConnectors");

            migrationBuilder.RenameColumn(
                name: "Type",
                table: "SystemEvents",
                newName: "ErrorCode");

            migrationBuilder.RenameColumn(
                name: "Source",
                table: "SystemEvents",
                newName: "EventSource");

            migrationBuilder.RenameColumn(
                name: "ReferenceId",
                table: "SystemEvents",
                newName: "CompanyId");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "SystemEvents",
                newName: "Desciption");

            migrationBuilder.AddColumn<int>(
                name: "Category",
                table: "SystemEvents",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
