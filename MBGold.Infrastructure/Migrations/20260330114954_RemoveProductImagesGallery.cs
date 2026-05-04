using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MBGold.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveProductImagesGallery : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProductImages");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProductImages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    Url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductImages_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "ProductImages",
                columns: new[] { "Id", "ProductId", "Url" },
                values: new object[,]
                {
                    { 1, new Guid("10000000-0000-0000-0000-000000000001"), "https://images.mb-gold.rs/products/prsten-dijamant.jpg" },
                    { 2, new Guid("10000000-0000-0000-0000-000000000002"), "https://images.mb-gold.rs/products/prsten-vintage.jpg" },
                    { 3, new Guid("10000000-0000-0000-0000-000000000003"), "https://images.mb-gold.rs/products/prsten-minimal.jpg" },
                    { 4, new Guid("10000000-0000-0000-0000-000000000004"), "https://images.mb-gold.rs/products/prsten-platina.jpg" },
                    { 5, new Guid("10000000-0000-0000-0000-000000000005"), "https://images.mb-gold.rs/products/prsten-srebro.jpg" },
                    { 6, new Guid("20000000-0000-0000-0000-000000000001"), "https://images.mb-gold.rs/products/ogrlica-zlato.jpg" },
                    { 7, new Guid("20000000-0000-0000-0000-000000000002"), "https://images.mb-gold.rs/products/ogrlica-srebrna.jpg" },
                    { 8, new Guid("20000000-0000-0000-0000-000000000003"), "https://images.mb-gold.rs/products/ogrlica-platina.jpg" },
                    { 9, new Guid("20000000-0000-0000-0000-000000000004"), "https://images.mb-gold.rs/products/ogrlica-biser.jpg" },
                    { 10, new Guid("20000000-0000-0000-0000-000000000005"), "https://images.mb-gold.rs/products/ogrlica-privjesak.jpg" },
                    { 11, new Guid("30000000-0000-0000-0000-000000000001"), "https://images.mb-gold.rs/products/narukvica-srebrna.jpg" },
                    { 12, new Guid("30000000-0000-0000-0000-000000000002"), "https://images.mb-gold.rs/products/narukvica-zlatna.jpg" },
                    { 13, new Guid("30000000-0000-0000-0000-000000000003"), "https://images.mb-gold.rs/products/narukvica-platina.jpg" },
                    { 14, new Guid("30000000-0000-0000-0000-000000000004"), "https://images.mb-gold.rs/products/narukvica-koza.jpg" },
                    { 15, new Guid("30000000-0000-0000-0000-000000000005"), "https://images.mb-gold.rs/products/narukvica-klasicna.jpg" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProductImages_ProductId",
                table: "ProductImages",
                column: "ProductId");
        }
    }
}
