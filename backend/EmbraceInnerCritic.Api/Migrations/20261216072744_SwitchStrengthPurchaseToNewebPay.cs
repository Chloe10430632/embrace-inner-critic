using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmbraceInnerCritic.Api.Migrations
{
    /// <inheritdoc />
    public partial class SwitchStrengthPurchaseToNewebPay : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PaymentProvider",
                table: "PaymentOrders",
                type: "character varying(32)",
                maxLength: 32,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PaymentProvider",
                table: "PaymentOrders");
        }
    }
}
