using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniLibraryAPI.Data.Migrations
{
    /// <inheritdoc />
    public partial class SomeChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookOrders_Books_BookId1",
                table: "BookOrders");

            migrationBuilder.DropIndex(
                name: "IX_BookOrders_BookId1",
                table: "BookOrders");

            migrationBuilder.DropColumn(
                name: "BookId1",
                table: "BookOrders");

            migrationBuilder.AlterColumn<long>(
                name: "BookId",
                table: "BookOrders",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.CreateIndex(
                name: "IX_BookOrders_BookId",
                table: "BookOrders",
                column: "BookId");

            migrationBuilder.AddForeignKey(
                name: "FK_BookOrders_Books_BookId",
                table: "BookOrders",
                column: "BookId",
                principalTable: "Books",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookOrders_Books_BookId",
                table: "BookOrders");

            migrationBuilder.DropIndex(
                name: "IX_BookOrders_BookId",
                table: "BookOrders");

            migrationBuilder.AlterColumn<int>(
                name: "BookId",
                table: "BookOrders",
                type: "integer",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<long>(
                name: "BookId1",
                table: "BookOrders",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BookOrders_BookId1",
                table: "BookOrders",
                column: "BookId1");

            migrationBuilder.AddForeignKey(
                name: "FK_BookOrders_Books_BookId1",
                table: "BookOrders",
                column: "BookId1",
                principalTable: "Books",
                principalColumn: "Id");
        }
    }
}
