using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ps.data.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    IsCompound = table.Column<bool>(type: "bit", nullable: false),
                    UrlImage = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                });

            migrationBuilder.CreateTable(
                name: "Results",
                columns: table => new
                {
                    ResultId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Score = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Results", x => x.ResultId);
                });

            migrationBuilder.InsertData(
                table: "Results",
                columns: new[] { "ResultId", "CreatedAt", "IsActive", "Name", "Score", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 10, 15, 0, 0, 0, 0, DateTimeKind.Utc), true, "Ana", "80", null },
                    { 2, new DateTime(2025, 10, 15, 0, 0, 0, 0, DateTimeKind.Utc), true, "Luis", "70", null },
                    { 3, new DateTime(2025, 10, 15, 0, 0, 0, 0, DateTimeKind.Utc), true, "Karla", "50", null },
                    { 4, new DateTime(2025, 10, 15, 0, 0, 0, 0, DateTimeKind.Utc), true, "Pedro", "45", null },
                    { 5, new DateTime(2025, 10, 15, 0, 0, 0, 0, DateTimeKind.Utc), true, "Martha", "30", null },
                    { 6, new DateTime(2025, 10, 15, 0, 0, 0, 0, DateTimeKind.Utc), true, "Leo", "25", null },
                    { 7, new DateTime(2025, 10, 15, 0, 0, 0, 0, DateTimeKind.Utc), true, "Laura", "20", null },
                    { 8, new DateTime(2025, 10, 15, 0, 0, 0, 0, DateTimeKind.Utc), true, "Sofía", "10", null },
                    { 9, new DateTime(2025, 10, 15, 0, 0, 0, 0, DateTimeKind.Utc), true, "Pablo", "100", null },
                    { 10, new DateTime(2025, 10, 15, 0, 0, 0, 0, DateTimeKind.Utc), true, "Tania", "95", null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_IsActive",
                table: "Products",
                column: "IsActive");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Results");
        }
    }
}
