using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmbraceInnerCritic.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddStrengthPurchase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "StrengthsPurchasedAt",
                table: "AspNetUsers",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PaymentOrders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    OrderId = table.Column<string>(type: "text", nullable: false),
                    TransactionId = table.Column<string>(type: "text", nullable: true),
                    Amount = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    PaidAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentOrders", x => x.Id);
                    table.ForeignKey("FK_PaymentOrders_AspNetUsers_UserId", x => x.UserId,
                        "AspNetUsers", "Id", onDelete: ReferentialAction.Cascade);
                });
            migrationBuilder.CreateIndex("IX_PaymentOrders_OrderId", "PaymentOrders", "OrderId", unique: true);
            migrationBuilder.CreateIndex("IX_PaymentOrders_TransactionId", "PaymentOrders", "TransactionId", unique: true);
            migrationBuilder.CreateIndex("IX_PaymentOrders_UserId", "PaymentOrders", "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable("PaymentOrders");
            migrationBuilder.DropColumn("StrengthsPurchasedAt", "AspNetUsers");
        }
    }
}
