using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HolyWater.Server.Migrations
{
    /// <inheritdoc />
    public partial class nina7 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "isFulfilled",
                table: "tblOrders",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "isFulfilled",
                table: "tblOrders");
        }
    }
}
