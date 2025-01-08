using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InfrastructureLogSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddIntervalField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Mode",
                table: "ChartConfigurations",
                newName: "Size");

            migrationBuilder.AddColumn<int>(
                name: "Api",
                table: "ChartConfigurations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Interval",
                table: "ChartConfigurations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Type",
                table: "ChartConfigurations",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Api",
                table: "ChartConfigurations");

            migrationBuilder.DropColumn(
                name: "Interval",
                table: "ChartConfigurations");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "ChartConfigurations");

            migrationBuilder.RenameColumn(
                name: "Size",
                table: "ChartConfigurations",
                newName: "Mode");
        }
    }
}
