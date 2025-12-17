using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace New_Online_Food_Ordering_System.Migrations
{
    /// <inheritdoc />
    public partial class NewOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsAvailable",
                table: "Tables");

            migrationBuilder.DropColumn(
                name: "QrCodeUrl",
                table: "Tables");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Orders");

            migrationBuilder.AddColumn<int>(
                name: "CurrentOrderId",
                table: "Tables",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CurrentOrderId1",
                table: "Tables",
                type: "int",
                nullable: true);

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tables_Orders_CurrentOrderId1",
                table: "Tables");

            migrationBuilder.DropIndex(
                name: "IX_Tables_CurrentOrderId1",
                table: "Tables");

            migrationBuilder.DropColumn(
                name: "CurrentOrderId",
                table: "Tables");

            migrationBuilder.DropColumn(
                name: "CurrentOrderId1",
                table: "Tables");

            migrationBuilder.AddColumn<bool>(
                name: "IsAvailable",
                table: "Tables",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "QrCodeUrl",
                table: "Tables",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
