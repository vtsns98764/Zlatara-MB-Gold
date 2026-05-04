using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MBGold.Domain.Entities;
using MBGold.Domain.Enums;

namespace MBGold.Domain.Interfaces;

public interface IProductRepository : IRepository<Product>
{
    Task<IEnumerable<Product>> GetByCategoryAsync(Guid categoryId);
    Task<IEnumerable<Product>> SearchAsync(string searchTerm);
    Task<IEnumerable<Product>> FilterAsync(string category, decimal? minPrice, decimal? maxPrice, Material? material);
}