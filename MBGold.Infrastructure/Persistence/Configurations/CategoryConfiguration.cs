using MBGold.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MBGold.Infrastructure.Persistence.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(c => c.Name)
            .IsUnique();

        builder.Property(c => c.Description);

        builder.HasMany(c => c.Products)
            .WithOne(p => p.Category)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new Category
            {
                Id = SeedData.RingsCategoryId,
                Name = "Prstenje",
                Description = "Elegantno prstenje za posebne trenutke."
            },
            new Category
            {
                Id = SeedData.NecklacesCategoryId,
                Name = "Ogrlice",
                Description = "Luksuzne ogrlice za svaki stil."
            },
            new Category
            {
                Id = SeedData.BraceletsCategoryId,
                Name = "Narukvice",
                Description = "Moderni i klasični modeli narukvica."
            });
    }
}
