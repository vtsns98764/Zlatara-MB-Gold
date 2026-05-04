using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MBGold.Domain.Entities;
using MBGold.Domain.Interfaces;
using MediatR;
using DomainCart = MBGold.Domain.Entities.Cart;

namespace MBGold.Application.Features.Cart.Commands.RemoveFromCart;

public class RemoveFromCartCommandHandler : IRequestHandler<RemoveFromCartCommand>
{
    private readonly ICartRepository _cartRepository;

    public RemoveFromCartCommandHandler(ICartRepository cartRepository)
    {
        _cartRepository = cartRepository;
    }

    public async Task Handle(RemoveFromCartCommand request, CancellationToken cancellationToken)
    {
        var cart = await FindCartByItemIdAsync(request.ItemId);
        if (cart is null)
        {
            throw new KeyNotFoundException($"Cart item with id '{request.ItemId}' was not found.");
        }

        var item = cart.Items.First(i => i.Id == request.ItemId);
        cart.Items.Remove(item);
        cart.UpdatedAt = DateTime.UtcNow;

        await _cartRepository.UpdateAsync(cart);
        await _cartRepository.SaveChangesAsync();
    }

    private async Task<DomainCart?> FindCartByItemIdAsync(Guid itemId)
    {
        var carts = await _cartRepository.GetAllAsync();

        foreach (var cart in carts)
        {
            var hydratedCart = await _cartRepository.GetByIdWithItemsAsync(cart.Id);
            if (hydratedCart?.Items.Any(i => i.Id == itemId) == true)
            {
                return hydratedCart;
            }
        }

        return null;
    }
}
