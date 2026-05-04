using System;
using System.Threading.Tasks;
using MBGold.Domain.Entities;

namespace MBGold.Domain.Interfaces;

public interface ICartRepository : IRepository<Cart>
{
    Task<Cart> GetByIdWithItemsAsync(Guid id);
}