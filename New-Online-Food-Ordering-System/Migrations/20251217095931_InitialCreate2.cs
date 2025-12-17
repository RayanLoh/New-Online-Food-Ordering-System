using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace New_Online_Food_Ordering_System.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tables_Orders_CurrentOrderId1",
                table: "Tables");

            migrationBuilder.DropIndex(
                name: "IX_Tables_CurrentOrderId1",
                table: "Tables");

            migrationBuilder.DropColumn(
                name: "CurrentOrderId1",
                table: "Tables");

            migrationBuilder.AlterColumn<string>(
                name: "ImageUrl",
                table: "MenuItems",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Tables_CurrentOrderId",
                table: "Tables",
                column: "CurrentOrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_Tables_Orders_CurrentOrderId",
                table: "Tables",
                column: "CurrentOrderId",
                principalTable: "Orders",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tables_Orders_CurrentOrderId",
                table: "Tables");

            migrationBuilder.DropIndex(
                name: "IX_Tables_CurrentOrderId",
                table: "Tables");

            migrationBuilder.AddColumn<int>(
                name: "CurrentOrderId1",
                table: "Tables",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ImageUrl",
                table: "MenuItems",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tables_CurrentOrderId1",
                table: "Tables",
                column: "CurrentOrderId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Tables_Orders_CurrentOrderId1",
                table: "Tables",
                column: "CurrentOrderId1",
                principalTable: "Orders",
                principalColumn: "Id");
        }
    }
}
