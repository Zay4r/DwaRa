using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MessengerLogger.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FacebookPsid = table.Column<string>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: false)
                },
                constraints: table => table.PrimaryKey("PK_Customers", x => x.Id));

            migrationBuilder.CreateTable(
                name: "Messages",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CustomerId = table.Column<int>(nullable: false),
                    FacebookMid = table.Column<string>(nullable: false),
                    SenderRole = table.Column<string>(nullable: false),
                    MessageText = table.Column<string>(nullable: true),
                    AttachmentUrl = table.Column<string>(nullable: true),
                    SentAt = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Messages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Messages_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Customers_FacebookPsid",
                table: "Customers",
                column: "FacebookPsid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Messages_FacebookMid",
                table: "Messages",
                column: "FacebookMid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Messages_CustomerId_SentAt",
                table: "Messages",
                columns: new[] { "CustomerId", "SentAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "Messages");
            migrationBuilder.DropTable(name: "Customers");
        }
    }
}
