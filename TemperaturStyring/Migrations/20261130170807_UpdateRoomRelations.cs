using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TemperaturStyring.Migrations
{
    /// <inheritdoc />
    public partial class UpdateRoomRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Windows_RoomId",
                table: "Windows");

            migrationBuilder.DropIndex(
                name: "IX_Heaters_RoomId",
                table: "Heaters");

            migrationBuilder.CreateIndex(
                name: "IX_Windows_RoomId",
                table: "Windows",
                column: "RoomId",
                unique: true,
                filter: "[RoomId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Heaters_RoomId",
                table: "Heaters",
                column: "RoomId",
                unique: true,
                filter: "[RoomId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Windows_RoomId",
                table: "Windows");

            migrationBuilder.DropIndex(
                name: "IX_Heaters_RoomId",
                table: "Heaters");

            migrationBuilder.CreateIndex(
                name: "IX_Windows_RoomId",
                table: "Windows",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_Heaters_RoomId",
                table: "Heaters",
                column: "RoomId");
        }
    }
}
