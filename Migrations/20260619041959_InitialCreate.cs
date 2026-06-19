using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace KTGK.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RoomTypes_BCS240030",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoomTypes_BCS240030", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Rooms_BCS240030",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Area = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsAvailable = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    RoomTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rooms_BCS240030", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Rooms_BCS240030_RoomTypes_BCS240030_RoomTypeId",
                        column: x => x.RoomTypeId,
                        principalTable: "RoomTypes_BCS240030",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RoomImages_BCS240030",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsThumbnail = table.Column<bool>(type: "bit", nullable: false),
                    RoomId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoomImages_BCS240030", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoomImages_BCS240030_Rooms_BCS240030_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Rooms_BCS240030",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "RoomTypes_BCS240030",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Phòng dành cho 1 người", "Phòng đơn" },
                    { 2, "Phòng dành cho 2 người", "Phòng đôi" },
                    { 3, "Phòng đầy đủ tiện nghi", "Phòng VIP" }
                });

            migrationBuilder.InsertData(
                table: "Rooms_BCS240030",
                columns: new[] { "Id", "Area", "Description", "IsAvailable", "Name", "Price", "RoomTypeId" },
                values: new object[,]
                {
                    { 1, 18m, "Tầng 1", true, "P101", 1500000m, 1 },
                    { 2, 20m, "Tầng 1", false, "P102", 1600000m, 1 },
                    { 3, 25m, "Tầng 2", true, "P201", 2200000m, 2 },
                    { 4, 28m, "Tầng 2", true, "P202", 2300000m, 2 },
                    { 5, 35m, "Tầng 3 - VIP", true, "P301", 3500000m, 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_RoomImages_BCS240030_RoomId",
                table: "RoomImages_BCS240030",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_BCS240030_RoomTypeId_Name",
                table: "Rooms_BCS240030",
                columns: new[] { "RoomTypeId", "Name" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RoomImages_BCS240030");

            migrationBuilder.DropTable(
                name: "Rooms_BCS240030");

            migrationBuilder.DropTable(
                name: "RoomTypes_BCS240030");
        }
    }
}
