using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MBGold.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AiGenerations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserImageUrl = table.Column<string>(type: "text", nullable: false),
                    JewelryImageUrl = table.Column<string>(type: "text", nullable: false),
                    GeneratedImageUrl = table.Column<string>(type: "text", nullable: false),
                    ModelName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AiGenerations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Carts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Carts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    Price_Amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    Price_Currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false, defaultValue: "RSD"),
                    Material = table.Column<int>(type: "integer", nullable: false),
                    CategoryId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    StockQuantity = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.CheckConstraint("CK_Products_StockQuantity_NonNegative", "\"StockQuantity\" >= 0");
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CartItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    UnitPrice_Amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    UnitPrice_Currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false, defaultValue: "RSD"),
                    CartId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CartItems", x => x.Id);
                    table.CheckConstraint("CK_CartItems_Quantity_Positive", "\"Quantity\" > 0");
                    table.ForeignKey(
                        name: "FK_CartItems_Carts_CartId",
                        column: x => x.CartId,
                        principalTable: "Carts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CartItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductImages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: false)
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
                table: "Categories",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), "Elegantno prstenje za posebne trenutke.", "Prstenje" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), "Luksuzne ogrlice za svaki stil.", "Ogrlice" },
                    { new Guid("33333333-3333-3333-3333-333333333333"), "Moderni i klasični modeli narukvica.", "Narukvice" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "CreatedAt", "Description", "Material", "Name", "Status", "StockQuantity", "UpdatedAt", "Price_Amount", "Price_Currency" },
                values: new object[,]
                {
                    { new Guid("10000000-0000-0000-0000-000000000001"), new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Klasični zlatni prsten sa centralnim dijamantom.", 0, "Prsten sa dijamantom", 0, 12, null, 15000m, "RSD" },
                    { new Guid("10000000-0000-0000-0000-000000000002"), new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Ručno izrađen prsten inspirisan retro dizajnom.", 0, "Vintage prsten", 0, 7, null, 18000m, "RSD" },
                    { new Guid("10000000-0000-0000-0000-000000000003"), new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Srebrni minimalistički model za svakodnevno nošenje.", 1, "Minimal silver prsten", 0, 18, null, 12000m, "RSD" },
                    { new Guid("10000000-0000-0000-0000-000000000004"), new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Platinasti prsten premium obrade.", 2, "Platinum elegance prsten", 0, 4, null, 22000m, "RSD" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "CreatedAt", "Description", "Material", "Name", "Status", "UpdatedAt", "Price_Amount", "Price_Currency" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000005"), new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Srebrni prsten ukrašen cirkonima.", 1, "Prsten sa cirkonima", 1, null, 9500m, "RSD" });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "CreatedAt", "Description", "Material", "Name", "Status", "StockQuantity", "UpdatedAt", "Price_Amount", "Price_Currency" },
                values: new object[,]
                {
                    { new Guid("20000000-0000-0000-0000-000000000001"), new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Elegantna ogrlica od 14k zlata.", 0, "Ogrlica od zlata", 0, 10, null, 25000m, "RSD" },
                    { new Guid("20000000-0000-0000-0000-000000000002"), new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Fina srebrna ogrlica sa motivom srca.", 1, "Srebrna ogrlica srca", 0, 13, null, 21000m, "RSD" },
                    { new Guid("20000000-0000-0000-0000-000000000003"), new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Masivna platinasta ogrlica modernog stila.", 2, "Platinum chain", 0, 3, null, 32000m, "RSD" },
                    { new Guid("20000000-0000-0000-0000-000000000004"), new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Klasična ogrlica sa prirodnim biserom.", 0, "Ogrlica sa biserom", 0, 6, null, 17000m, "RSD" },
                    { new Guid("20000000-0000-0000-0000-000000000005"), new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Dvoslojna srebrna ogrlica urbanog dizajna.", 1, "Layered srebrna ogrlica", 2, 1, null, 14000m, "RSD" },
                    { new Guid("30000000-0000-0000-0000-000000000001"), new Guid("33333333-3333-3333-3333-333333333333"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Klasična srebrna narukvica visokog sjaja.", 1, "Srebrna narukvica", 0, 20, null, 8000m, "RSD" },
                    { new Guid("30000000-0000-0000-0000-000000000002"), new Guid("33333333-3333-3333-3333-333333333333"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Diskretna zlatna narukvica za elegantan izgled.", 0, "Zlatna narukvica slim", 0, 11, null, 11500m, "RSD" },
                    { new Guid("30000000-0000-0000-0000-000000000003"), new Guid("33333333-3333-3333-3333-333333333333"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Otvorena platinska narukvica premium kvaliteta.", 2, "Platinum cuff narukvica", 0, 5, null, 29000m, "RSD" },
                    { new Guid("30000000-0000-0000-0000-000000000004"), new Guid("33333333-3333-3333-3333-333333333333"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Kombinacija kože i srebrne kopče.", 1, "Kožna narukvica sa kopčom", 0, 15, null, 13000m, "RSD" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "CreatedAt", "Description", "Material", "Name", "Status", "UpdatedAt", "Price_Amount", "Price_Currency" },
                values: new object[] { new Guid("30000000-0000-0000-0000-000000000005"), new Guid("33333333-3333-3333-3333-333333333333"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Tradicionalni model narukvice za poklon.", 0, "Klasična narukvica", 1, null, 5000m, "RSD" });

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
                name: "IX_CartItems_CartId",
                table: "CartItems",
                column: "CartId");

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_ProductId",
                table: "CartItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Name",
                table: "Categories",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductImages_ProductId",
                table: "ProductImages",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AiGenerations");

            migrationBuilder.DropTable(
                name: "CartItems");

            migrationBuilder.DropTable(
                name: "ProductImages");

            migrationBuilder.DropTable(
                name: "Carts");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
