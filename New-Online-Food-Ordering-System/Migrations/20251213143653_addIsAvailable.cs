using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace New_Online_Food_Ordering_System.Migrations
{
    /// <inheritdoc />
    public partial class addIsAvailable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 2);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "MenuItems",
                columns: new[] { "Id", "Category", "CreatedAt", "Description", "ImageUrl", "IsAvailable", "Name", "Price" },
                values: new object[,]
                {
                    { 1, "Main", new DateTime(2025, 12, 5, 21, 45, 23, 982, DateTimeKind.Local).AddTicks(7378), "Cyberpunk style burger", "https://images.unsplash.com/photo-1568901346375-23c9450c58cd", true, "Neon Burger", 15.99m },
                    { 2, "Main", new DateTime(2025, 12, 5, 21, 45, 23, 982, DateTimeKind.Local).AddTicks(7398), "Pizza with multiple states", "https://images.unsplash.com/photo-1513104890138-7c749659a591", true, "Quantum Pizza", 22.50m }
                });
        }
    }
}
