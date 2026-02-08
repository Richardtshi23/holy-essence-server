using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HolyWater.Server.Migrations
{
    /// <inheritdoc />
    public partial class reviewsnewprop : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UserName",
                table: "Reviews",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "Stars",
                table: "Reviews",
                newName: "rating");

            migrationBuilder.AddColumn<int>(
                name: "UserAccountId",
                table: "tblOrders",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UserAccountId",
                table: "Reviews",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "Reviews",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_tblOrders_UserAccountId",
                table: "tblOrders",
                column: "UserAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_UserAccountId",
                table: "Reviews",
                column: "UserAccountId");

            migrationBuilder.AddForeignKey(
                name: "FK_Reviews_tblUserAccount_UserAccountId",
                table: "Reviews",
                column: "UserAccountId",
                principalTable: "tblUserAccount",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_tblOrders_tblUserAccount_UserAccountId",
                table: "tblOrders",
                column: "UserAccountId",
                principalTable: "tblUserAccount",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reviews_tblUserAccount_UserAccountId",
                table: "Reviews");

            migrationBuilder.DropForeignKey(
                name: "FK_tblOrders_tblUserAccount_UserAccountId",
                table: "tblOrders");

            migrationBuilder.DropIndex(
                name: "IX_tblOrders_UserAccountId",
                table: "tblOrders");

            migrationBuilder.DropIndex(
                name: "IX_Reviews_UserAccountId",
                table: "Reviews");

            migrationBuilder.DropColumn(
                name: "UserAccountId",
                table: "tblOrders");

            migrationBuilder.DropColumn(
                name: "UserAccountId",
                table: "Reviews");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Reviews");

            migrationBuilder.RenameColumn(
                name: "rating",
                table: "Reviews",
                newName: "Stars");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Reviews",
                newName: "UserName");
        }
    }
}
