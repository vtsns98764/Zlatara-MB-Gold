using System;
using MBGold.Domain.Entities;
using MBGold.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MBGold.Infrastructure.Persistence.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    private static readonly DateTime SeedCreatedAt = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.ProductCode)
            .HasMaxLength(11)
            .IsRequired();

        builder.HasIndex(p => p.ProductCode)
            .IsUnique();

        builder.Property(p => p.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(p => p.Description);

        builder.Property(p => p.PrimaryImageUrl)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(p => p.Material)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(p => p.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(p => p.StockQuantity)
            .HasDefaultValue(0)
            .IsRequired();

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Products_StockQuantity_NonNegative", "\"StockQuantity\" >= 0");
            t.HasCheckConstraint("CK_Products_PrimaryImageUrl_NotEmpty", "char_length(\"PrimaryImageUrl\") > 0");
            t.HasCheckConstraint("CK_Products_ProductCode_Format", "\"ProductCode\" ~ '^[A-Z0-9]{3}-[A-Z0-9]{3}-[A-Z0-9]{3}$'");
        });

        builder.Property(p => p.CreatedAt)
            .IsRequired();

        builder.Property(p => p.UpdatedAt);

        builder.HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.OwnsOne(p => p.Price, priceBuilder =>
        {
            priceBuilder.Property(p => p.Amount)
                .HasColumnName("Price_Amount")
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            priceBuilder.Property(p => p.Currency)
                .HasColumnName("Price_Currency")
                .HasMaxLength(3)
                .HasDefaultValue("RSD")
                .IsRequired();

            priceBuilder.HasData(
                new { ProductId = Guid.Parse("10000000-0000-0000-0000-000000000001"), Amount = 15000m, Currency = "RSD" },
                new { ProductId = Guid.Parse("10000000-0000-0000-0000-000000000002"), Amount = 18000m, Currency = "RSD" },
                new { ProductId = Guid.Parse("10000000-0000-0000-0000-000000000003"), Amount = 12000m, Currency = "RSD" },
                new { ProductId = Guid.Parse("10000000-0000-0000-0000-000000000004"), Amount = 22000m, Currency = "RSD" },
                new { ProductId = Guid.Parse("10000000-0000-0000-0000-000000000005"), Amount = 9500m, Currency = "RSD" },
                new { ProductId = Guid.Parse("20000000-0000-0000-0000-000000000001"), Amount = 25000m, Currency = "RSD" },
                new { ProductId = Guid.Parse("20000000-0000-0000-0000-000000000002"), Amount = 21000m, Currency = "RSD" },
                new { ProductId = Guid.Parse("20000000-0000-0000-0000-000000000003"), Amount = 32000m, Currency = "RSD" },
                new { ProductId = Guid.Parse("20000000-0000-0000-0000-000000000004"), Amount = 17000m, Currency = "RSD" },
                new { ProductId = Guid.Parse("20000000-0000-0000-0000-000000000005"), Amount = 14000m, Currency = "RSD" },
                new { ProductId = Guid.Parse("30000000-0000-0000-0000-000000000001"), Amount = 8000m, Currency = "RSD" },
                new { ProductId = Guid.Parse("30000000-0000-0000-0000-000000000002"), Amount = 11500m, Currency = "RSD" },
                new { ProductId = Guid.Parse("30000000-0000-0000-0000-000000000003"), Amount = 29000m, Currency = "RSD" },
                new { ProductId = Guid.Parse("30000000-0000-0000-0000-000000000004"), Amount = 13000m, Currency = "RSD" },
                new { ProductId = Guid.Parse("30000000-0000-0000-0000-000000000005"), Amount = 5000m, Currency = "RSD" });
        });

        builder.HasData(
            new Product
            {
                Id = Guid.Parse("10000000-0000-0000-0000-000000000001"),
                ProductCode = "PRS-001-001",
                Name = "Prsten sa dijamantom",
                Description = "Klasični zlatni prsten sa centralnim dijamantom.",
                PrimaryImageUrl = "https://images.mb-gold.rs/products/prsten-dijamant.jpg",
                Material = Material.Gold,
                CategoryId = SeedData.RingsCategoryId,
                Status = ProductStatus.Available,
                StockQuantity = 12,
                CreatedAt = SeedCreatedAt
            },
            new Product
            {
                Id = Guid.Parse("10000000-0000-0000-0000-000000000002"),
                ProductCode = "PRS-001-002",
                Name = "Vintage prsten",
                Description = "Ručno izrađen prsten inspirisan retro dizajnom.",
                PrimaryImageUrl = "https://images.mb-gold.rs/products/prsten-vintage.jpg",
                Material = Material.Gold,
                CategoryId = SeedData.RingsCategoryId,
                Status = ProductStatus.Available,
                StockQuantity = 7,
                CreatedAt = SeedCreatedAt
            },
            new Product
            {
                Id = Guid.Parse("10000000-0000-0000-0000-000000000003"),
                ProductCode = "PRS-001-003",
                Name = "Minimal silver prsten",
                Description = "Srebrni minimalistički model za svakodnevno nošenje.",
                PrimaryImageUrl = "https://images.mb-gold.rs/products/prsten-minimal.jpg",
                Material = Material.Silver,
                CategoryId = SeedData.RingsCategoryId,
                Status = ProductStatus.Available,
                StockQuantity = 18,
                CreatedAt = SeedCreatedAt
            },
            new Product
            {
                Id = Guid.Parse("10000000-0000-0000-0000-000000000004"),
                ProductCode = "PRS-001-004",
                Name = "Platinum elegance prsten",
                Description = "Platinasti prsten premium obrade.",
                PrimaryImageUrl = "https://images.mb-gold.rs/products/prsten-platina.jpg",
                Material = Material.Platinum,
                CategoryId = SeedData.RingsCategoryId,
                Status = ProductStatus.Available,
                StockQuantity = 4,
                CreatedAt = SeedCreatedAt
            },
            new Product
            {
                Id = Guid.Parse("10000000-0000-0000-0000-000000000005"),
                ProductCode = "PRS-001-005",
                Name = "Prsten sa cirkonima",
                Description = "Srebrni prsten ukrašen cirkonima.",
                PrimaryImageUrl = "https://images.mb-gold.rs/products/prsten-srebro.jpg",
                Material = Material.Silver,
                CategoryId = SeedData.RingsCategoryId,
                Status = ProductStatus.OutOfStock,
                StockQuantity = 0,
                CreatedAt = SeedCreatedAt
            },
            new Product
            {
                Id = Guid.Parse("20000000-0000-0000-0000-000000000001"),
                ProductCode = "OGR-001-001",
                Name = "Ogrlica od zlata",
                Description = "Elegantna ogrlica od 14k zlata.",
                PrimaryImageUrl = "https://images.mb-gold.rs/products/ogrlica-zlato.jpg",
                Material = Material.Gold,
                CategoryId = SeedData.NecklacesCategoryId,
                Status = ProductStatus.Available,
                StockQuantity = 10,
                CreatedAt = SeedCreatedAt
            },
            new Product
            {
                Id = Guid.Parse("20000000-0000-0000-0000-000000000002"),
                ProductCode = "OGR-001-002",
                Name = "Srebrna ogrlica srca",
                Description = "Fina srebrna ogrlica sa motivom srca.",
                PrimaryImageUrl = "https://images.mb-gold.rs/products/ogrlica-srebrna.jpg",
                Material = Material.Silver,
                CategoryId = SeedData.NecklacesCategoryId,
                Status = ProductStatus.Available,
                StockQuantity = 13,
                CreatedAt = SeedCreatedAt
            },
            new Product
            {
                Id = Guid.Parse("20000000-0000-0000-0000-000000000003"),
                ProductCode = "OGR-001-003",
                Name = "Platinum chain",
                Description = "Masivna platinasta ogrlica modernog stila.",
                PrimaryImageUrl = "https://images.mb-gold.rs/products/ogrlica-platina.jpg",
                Material = Material.Platinum,
                CategoryId = SeedData.NecklacesCategoryId,
                Status = ProductStatus.Available,
                StockQuantity = 3,
                CreatedAt = SeedCreatedAt
            },
            new Product
            {
                Id = Guid.Parse("20000000-0000-0000-0000-000000000004"),
                ProductCode = "OGR-001-004",
                Name = "Ogrlica sa biserom",
                Description = "Klasična ogrlica sa prirodnim biserom.",
                PrimaryImageUrl = "https://images.mb-gold.rs/products/ogrlica-biser.jpg",
                Material = Material.Gold,
                CategoryId = SeedData.NecklacesCategoryId,
                Status = ProductStatus.Available,
                StockQuantity = 6,
                CreatedAt = SeedCreatedAt
            },
            new Product
            {
                Id = Guid.Parse("20000000-0000-0000-0000-000000000005"),
                ProductCode = "OGR-001-005",
                Name = "Layered srebrna ogrlica",
                Description = "Dvoslojna srebrna ogrlica urbanog dizajna.",
                PrimaryImageUrl = "https://images.mb-gold.rs/products/ogrlica-privjesak.jpg",
                Material = Material.Silver,
                CategoryId = SeedData.NecklacesCategoryId,
                Status = ProductStatus.Discontinued,
                StockQuantity = 1,
                CreatedAt = SeedCreatedAt
            },
            new Product
            {
                Id = Guid.Parse("30000000-0000-0000-0000-000000000001"),
                ProductCode = "NRK-001-001",
                Name = "Srebrna narukvica",
                Description = "Klasična srebrna narukvica visokog sjaja.",
                PrimaryImageUrl = "https://images.mb-gold.rs/products/narukvica-srebrna.jpg",
                Material = Material.Silver,
                CategoryId = SeedData.BraceletsCategoryId,
                Status = ProductStatus.Available,
                StockQuantity = 20,
                CreatedAt = SeedCreatedAt
            },
            new Product
            {
                Id = Guid.Parse("30000000-0000-0000-0000-000000000002"),
                ProductCode = "NRK-001-002",
                Name = "Zlatna narukvica slim",
                Description = "Diskretna zlatna narukvica za elegantan izgled.",
                PrimaryImageUrl = "https://images.mb-gold.rs/products/narukvica-zlatna.jpg",
                Material = Material.Gold,
                CategoryId = SeedData.BraceletsCategoryId,
                Status = ProductStatus.Available,
                StockQuantity = 11,
                CreatedAt = SeedCreatedAt
            },
            new Product
            {
                Id = Guid.Parse("30000000-0000-0000-0000-000000000003"),
                ProductCode = "NRK-001-003",
                Name = "Platinum cuff narukvica",
                Description = "Otvorena platinska narukvica premium kvaliteta.",
                PrimaryImageUrl = "https://images.mb-gold.rs/products/narukvica-platina.jpg",
                Material = Material.Platinum,
                CategoryId = SeedData.BraceletsCategoryId,
                Status = ProductStatus.Available,
                StockQuantity = 5,
                CreatedAt = SeedCreatedAt
            },
            new Product
            {
                Id = Guid.Parse("30000000-0000-0000-0000-000000000004"),
                ProductCode = "NRK-001-004",
                Name = "Kožna narukvica sa kopčom",
                Description = "Kombinacija kože i srebrne kopče.",
                PrimaryImageUrl = "https://images.mb-gold.rs/products/narukvica-koza.jpg",
                Material = Material.Silver,
                CategoryId = SeedData.BraceletsCategoryId,
                Status = ProductStatus.Available,
                StockQuantity = 15,
                CreatedAt = SeedCreatedAt
            },
            new Product
            {
                Id = Guid.Parse("30000000-0000-0000-0000-000000000005"),
                ProductCode = "NRK-001-005",
                Name = "Klasična narukvica",
                Description = "Tradicionalni model narukvice za poklon.",
                PrimaryImageUrl = "https://images.mb-gold.rs/products/narukvica-klasicna.jpg",
                Material = Material.Gold,
                CategoryId = SeedData.BraceletsCategoryId,
                Status = ProductStatus.OutOfStock,
                StockQuantity = 0,
                CreatedAt = SeedCreatedAt
            });
    }
}
