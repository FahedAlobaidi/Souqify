using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Souqify.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCompareAtPriceAndMPN : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "CompareAtPrice",
                table: "Products",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ManufacturerPartNumber",
                table: "Products",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_Brand_ManufacturerPartNumber",
                table: "Products",
                columns: new[] { "Brand", "ManufacturerPartNumber" },
                unique: true,
                filter: "\"ManufacturerPartNumber\" IS NOT NULL");

            migrationBuilder.AddCheckConstraint(
                name: "CK_CompareAtPrice_MoreThanBasePrice",
                table: "Products",
                sql: "\"CompareAtPrice\" IS NULL OR \"CompareAtPrice\" > \"BasePrice\"");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Products_Brand_ManufacturerPartNumber",
                table: "Products");

            migrationBuilder.DropCheckConstraint(
                name: "CK_CompareAtPrice_MoreThanBasePrice",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "CompareAtPrice",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "ManufacturerPartNumber",
                table: "Products");
        }
    }
}
