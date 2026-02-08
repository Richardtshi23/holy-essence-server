using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HolyWater.Server.Migrations
{
    /// <inheritdoc />
    public partial class nina6 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblOrders_tblProducts_ProductId",
                table: "tblOrders");

            migrationBuilder.DropIndex(
                name: "IX_tblOrders_ProductId",
                table: "tblOrders");

            migrationBuilder.DropColumn(
                name: "ProductId",
                table: "tblOrders");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProductId",
                table: "tblOrders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_tblOrders_ProductId",
                table: "tblOrders",
                column: "ProductId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblOrders_tblProducts_ProductId",
                table: "tblOrders",
                column: "ProductId",
                principalTable: "tblProducts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
