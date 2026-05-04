using MBGold.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MBGold.Infrastructure.Persistence;

public class MBGoldDbContext : DbContext
{
    public MBGoldDbContext(DbContextOptions<MBGoldDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<AiGeneration> AiGenerations => Set<AiGeneration>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MBGoldDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
