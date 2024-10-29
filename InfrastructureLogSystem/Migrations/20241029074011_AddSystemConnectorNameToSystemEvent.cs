using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InfrastructureLogSystem.Migrations
{
    public partial class AddSystemConnectorNameToSystemEvent : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Add the new column to hold SystemConnector name
            migrationBuilder.AddColumn<string>(
                name: "SystemConnectorName",
                table: "SystemEvents",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            // Update SystemConnectorName for existing records by joining with SystemConnector table
            migrationBuilder.Sql(
                @"
                UPDATE se
                SET se.SystemConnectorName = sc.Name
                FROM SystemEvents se
                INNER JOIN SystemConnectors sc ON se.ApiEndpointId = sc.SystemId
                ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Remove the column if the migration is rolled back
            migrationBuilder.DropColumn(
                name: "SystemConnectorName",
                table: "SystemEvents");
        }
    }
}
