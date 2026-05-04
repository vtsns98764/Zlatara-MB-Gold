using System.Collections.Generic;
using System.Threading.Tasks;
using MBGold.Domain.Entities;

namespace MBGold.Domain.Interfaces;

public interface IAiGenerationRepository : IRepository<AiGeneration>
{
    Task<IEnumerable<AiGeneration>> GetByUserAsync(string userId);
}