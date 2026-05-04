using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MBGold.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ProductPrimaryImageRequired : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PrimaryImageUrl",
                table: "Products",
                type: "character varying(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                column: "PrimaryImageUrl",
                value: "https://images.mb-gold.rs/products/prsten-dijamant.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000002"),
                column: "PrimaryImageUrl",
                value: "https://images.mb-gold.rs/products/prsten-vintage.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000003"),
                column: "PrimaryImageUrl",
                value: "https://images.mb-gold.rs/products/prsten-minimal.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000004"),
                column: "PrimaryImageUrl",
                value: "https://images.mb-gold.rs/products/prsten-platina.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000005"),
                column: "PrimaryImageUrl",
                value: "https://images.mb-gold.rs/products/prsten-srebro.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000001"),
                column: "PrimaryImageUrl",
                value: "https://images.mb-gold.rs/products/ogrlica-zlato.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"),
                column: "PrimaryImageUrl",
                value: "https://images.mb-gold.rs/products/ogrlica-srebrna.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000003"),
                column: "PrimaryImageUrl",
                value: "https://images.mb-gold.rs/products/ogrlica-platina.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000004"),
                column: "PrimaryImageUrl",
                value: "https://images.mb-gold.rs/products/ogrlica-biser.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000005"),
                column: "PrimaryImageUrl",
                value: "https://images.mb-gold.rs/products/ogrlica-privjesak.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000001"),
                column: "PrimaryImageUrl",
                value: "https://images.mb-gold.rs/products/narukvica-srebrna.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000002"),
                column: "PrimaryImageUrl",
                value: "https://images.mb-gold.rs/products/narukvica-zlatna.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"),
                column: "PrimaryImageUrl",
                value: "https://images.mb-gold.rs/products/narukvica-platina.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000004"),
                column: "PrimaryImageUrl",
                value: "https://images.mb-gold.rs/products/narukvica-koza.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000005"),
                column: "PrimaryImageUrl",
                value: "https://images.mb-gold.rs/products/narukvica-klasicna.jpg");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Products_PrimaryImageUrl_NotEmpty",
                table: "Products",
                sql: "char_length(\"PrimaryImageUrl\") > 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Products_PrimaryImageUrl_NotEmpty",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PrimaryImageUrl",
                table: "Products");
        }
    }
}
