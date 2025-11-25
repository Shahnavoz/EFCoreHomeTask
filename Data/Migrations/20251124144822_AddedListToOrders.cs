using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniLibraryAPI.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddedListToOrders : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_BookOrders_BookOrdersId",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_Orders_BookOrdersId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "BookOrdersId",
                table: "Orders");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "BookOrdersId",
                table: "Orders",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_BookOrdersId",
                table: "Orders",
                column: "BookOrdersId");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_BookOrders_BookOrdersId",
                table: "Orders",
                column: "BookOrdersId",
                principalTable: "BookOrders",
                principalColumn: "Id");
        }
    }
}
