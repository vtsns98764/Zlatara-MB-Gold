using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MBGold.Domain.Entities;
using MBGold.Domain.Enums;
using MBGold.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MBGold.Infrastructure.Persistence.Repositories;

public class ProductRepository : GenericRepository<Product>, IProductRepository
{
    public ProductRepository(MBGoldDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<IEnumerable<Product>> GetByCategoryAsync(Guid categoryId)
    {
        return await _dbSet
            .Where(p => p.CategoryId == categoryId)
            .Include(p => p.Category)
            .ToListAsync();
    }

    public async Task<IEnumerable<Product>> SearchAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return await GetAllAsync();

        var lowerSearchTerm = searchTerm.ToLower();

        return await _dbSet
            .Where(p => p.Name.ToLower().Contains(lowerSearchTerm) || 
                        p.Description.ToLower().Contains(lowerSearchTerm))
            .Include(p => p.Category)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<IEnumerable<Product>> FilterAsync(
        string category,
        decimal? minPrice,
        decimal? maxPrice,
        Material? material)
    {
        var query = _dbSet.Include(p => p.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(category))
        {
            if (Guid.TryParse(category, out var categoryGuid))
            {
                query = query.Where(p => p.CategoryId == categoryGuid);
            }
            else
            {
                var lowerCategory = category.ToLower();
                query = query.Where(p => p.Category != null && p.Category.Name.ToLower() == lowerCategory);
            }
        }

        if (minPrice.HasValue)
        {
            query = query.Where(p => p.Price.Amount >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            query = query.Where(p => p.Price.Amount <= maxPrice.Value);
        }

        if (material.HasValue)
        {
            query = query.Where(p => p.Material == material.Value);
        }

        return await query
            .AsNoTracking()
            .ToListAsync();
    }
}
