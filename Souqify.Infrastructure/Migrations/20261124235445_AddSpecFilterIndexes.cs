using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Souqify.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSpecFilterIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ProductSpecValues_SpecAttributeId",
                table: "ProductSpecValues");

            migrationBuilder.CreateIndex(
                name: "IX_ProductSpecValues_SpecAttributeId_NumberValue",
                table: "ProductSpecValues",
                columns: new[] { "SpecAttributeId", "NumberValue" })
                .Annotation("Npgsql:IndexInclude", new[] { "ProductId" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductSpecValues_SpecAttributeId_OptionId",
                table: "ProductSpecValues",
                columns: new[] { "SpecAttributeId", "OptionId" })
                .Annotation("Npgsql:IndexInclude", new[] { "ProductId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ProductSpecValues_SpecAttributeId_NumberValue",
                table: "ProductSpecValues");

            migrationBuilder.DropIndex(
                name: "IX_ProductSpecValues_SpecAttributeId_OptionId",
                table: "ProductSpecValues");

            migrationBuilder.CreateIndex(
                name: "IX_ProductSpecValues_SpecAttributeId",
                table: "ProductSpecValues",
                column: "SpecAttributeId");
        }
    }
}
