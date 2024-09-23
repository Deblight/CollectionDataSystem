using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InfrastructureLogSystem.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "Systems");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "Systems");

            migrationBuilder.RenameColumn(
                name: "EventType",
                table: "Events",
                newName: "ErrorCode");

            migrationBuilder.RenameColumn(
                name: "CodeEvent",
                table: "Events",
                newName: "StackTrace");

            migrationBuilder.AddColumn<int>(
                name: "Category",
                table: "Events",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Events",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "EventSource",
                table: "Events",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "Events",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<double>(
                name: "ResponseTime",
                table: "Events",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Category",
                table: "Events");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Events");

            migrationBuilder.DropColumn(
                name: "EventSource",
                table: "Events");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "Events");

            migrationBuilder.DropColumn(
                name: "ResponseTime",
                table: "Events");

            migrationBuilder.RenameColumn(
                name: "StackTrace",
                table: "Events",
                newName: "CodeEvent");

            migrationBuilder.RenameColumn(
                name: "ErrorCode",
                table: "Events",
                newName: "EventType");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Systems",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "Systems",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
