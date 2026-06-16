using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MessengerLogger.Migrations
{
    /// <inheritdoc />
    public partial class DropOrderProductColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Product",
                table: "Orders");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Product",
                table: "Orders",
                type: "TEXT",
                nullable: true);
        }
    }
}
