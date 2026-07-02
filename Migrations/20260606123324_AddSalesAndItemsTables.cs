using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gamingstore.Migrations
{
    /// <inheritdoc />
    public partial class AddSalesAndItemsTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_SaleItems_product_id",
                table: "SaleItems",
                column: "product_id");

            migrationBuilder.AddForeignKey(
                name: "FK_SaleItems_Products_product_id",
                table: "SaleItems",
                column: "product_id",
                principalTable: "Products",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SaleItems_Products_product_id",
                table: "SaleItems");

            migrationBuilder.DropIndex(
                name: "IX_SaleItems_product_id",
                table: "SaleItems");
        }
    }
}
