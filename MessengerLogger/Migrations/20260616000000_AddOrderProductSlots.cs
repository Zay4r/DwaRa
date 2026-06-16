using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MessengerLogger.Migrations
{
    /// <inheritdoc />
    public partial class AddOrderProductSlots : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            for (var index = 1; index <= 10; index++)
            {
                migrationBuilder.AddColumn<string>(
                    name: $"Product_{index}",
                    table: "Orders",
                    type: "TEXT",
                    nullable: true);
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            for (var index = 1; index <= 10; index++)
            {
                migrationBuilder.DropColumn(
                    name: $"Product_{index}",
                    table: "Orders");
            }
        }
    }
}
