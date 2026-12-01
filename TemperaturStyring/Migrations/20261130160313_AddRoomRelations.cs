using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TemperaturStyring.Migrations
{
    /// <inheritdoc />
    public partial class AddRoomRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RoomId",
                table: "Windows",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RoomId",
                table: "Thermometers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RoomId",
                table: "Heaters",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Rooms",
                columns: table => new
                {
                    RoomId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rooms", x => x.RoomId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Windows_RoomId",
                table: "Windows",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_Thermometers_RoomId",
                table: "Thermometers",
                column: "RoomId",
                unique: true,
                filter: "[RoomId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Heaters_RoomId",
                table: "Heaters",
                column: "RoomId");

            migrationBuilder.AddForeignKey(
                name: "FK_Heaters_Rooms_RoomId",
                table: "Heaters",
                column: "RoomId",
                principalTable: "Rooms",
                principalColumn: "RoomId");

            migrationBuilder.AddForeignKey(
                name: "FK_Thermometers_Rooms_RoomId",
                table: "Thermometers",
                column: "RoomId",
                principalTable: "Rooms",
                principalColumn: "RoomId");

            migrationBuilder.AddForeignKey(
                name: "FK_Windows_Rooms_RoomId",
                table: "Windows",
                column: "RoomId",
                principalTable: "Rooms",
                principalColumn: "RoomId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Heaters_Rooms_RoomId",
                table: "Heaters");

            migrationBuilder.DropForeignKey(
                name: "FK_Thermometers_Rooms_RoomId",
                table: "Thermometers");

            migrationBuilder.DropForeignKey(
                name: "FK_Windows_Rooms_RoomId",
                table: "Windows");

            migrationBuilder.DropTable(
                name: "Rooms");

            migrationBuilder.DropIndex(
                name: "IX_Windows_RoomId",
                table: "Windows");

            migrationBuilder.DropIndex(
                name: "IX_Thermometers_RoomId",
                table: "Thermometers");

            migrationBuilder.DropIndex(
                name: "IX_Heaters_RoomId",
                table: "Heaters");

            migrationBuilder.DropColumn(
                name: "RoomId",
                table: "Windows");

            migrationBuilder.DropColumn(
                name: "RoomId",
                table: "Thermometers");

            migrationBuilder.DropColumn(
                name: "RoomId",
                table: "Heaters");
        }
    }
}
