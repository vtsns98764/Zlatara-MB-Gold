using MBGold.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MBGold.Infrastructure.Persistence.Configurations;

public class AiGenerationConfiguration : IEntityTypeConfiguration<AiGeneration>
{
    public void Configure(EntityTypeBuilder<AiGeneration> builder)
    {
        builder.ToTable("AiGenerations");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.UserImageUrl)
            .IsRequired();

        builder.Property(a => a.JewelryImageUrl)
            .IsRequired();

        builder.Property(a => a.GeneratedImageUrl)
            .IsRequired();

        builder.Property(a => a.GeneratedImagePublicId)
            .HasMaxLength(200);

        builder.Property(a => a.ModelName)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(a => a.CreatedAt)
            .IsRequired();
    }
}
