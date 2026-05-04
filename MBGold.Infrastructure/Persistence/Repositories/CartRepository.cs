using System;
using System.Threading.Tasks;
using MBGold.Domain.Entities;
using MBGold.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MBGold.Infrastructure.Persistence.Repositories;

public class CartRepository : GenericRepository<Cart>, ICartRepository
{
    public CartRepository(MBGoldDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<Cart?> GetByIdWithItemsAsync(Guid id)
    {
        return await _dbSet
            .Include(c => c.Items)
                .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.Id == id);
    }
}
