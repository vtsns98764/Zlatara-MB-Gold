using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MBGold.Domain.Entities;
using MBGold.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MBGold.Infrastructure.Persistence.Repositories;

public class AiGenerationRepository : GenericRepository<AiGeneration>, IAiGenerationRepository
{
    public AiGenerationRepository(MBGoldDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<IEnumerable<AiGeneration>> GetByUserAsync(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return Enumerable.Empty<AiGeneration>();

        return await _dbSet
            .AsNoTracking()
            .ToListAsync();
    }
}
