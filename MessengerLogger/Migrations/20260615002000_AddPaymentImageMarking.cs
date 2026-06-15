using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MessengerLogger.Migrations
{
    /// <inheritdoc />
    public partial class AddPaymentImageMarking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsPaymentImage",
                table: "Messages",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "PaymentMarkedAt",
                table: "Messages",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PaymentMarkedByMessageId",
                table: "Messages",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Messages_CustomerId_IsPaymentImage_PaymentMarkedAt",
                table: "Messages",
                columns: new[] { "CustomerId", "IsPaymentImage", "PaymentMarkedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Messages_CustomerId_IsPaymentImage_PaymentMarkedAt",
                table: "Messages");

            migrationBuilder.DropColumn(
                name: "IsPaymentImage",
                table: "Messages");

            migrationBuilder.DropColumn(
                name: "PaymentMarkedAt",
                table: "Messages");

            migrationBuilder.DropColumn(
                name: "PaymentMarkedByMessageId",
                table: "Messages");
        }
    }
}
