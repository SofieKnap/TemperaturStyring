using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TemperaturStyring.Migrations
{
    public partial class AddCo2PpmToTemperatureReading : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Co2Ppm",
                table: "TemperatureReadings",
                type: "float",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Co2Ppm",
                table: "TemperatureReadings");
        }
    }
}