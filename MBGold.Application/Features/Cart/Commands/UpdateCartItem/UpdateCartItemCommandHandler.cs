using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MBGold.Domain.Entities;
using MBGold.Domain.Interfaces;
using MediatR;
using DomainCart = MBGold.Domain.Entities.Cart;

namespace MBGold.Application.Features.Cart.Commands.UpdateCartItem;

public class UpdateCartItemCommandHandler : IRequestHandler<UpdateCartItemCommand>
{
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;

    public UpdateCartItemCommandHandler(ICartRepository cartRepository, IProductRepository productRepository)
    {
        _cartRepository = cartRepository;
        _productRepository = productRepository;
    }

    public async Task Handle(UpdateCartItemCommand request, CancellationToken cancellationToken)
    {
        var cart = await FindCartByItemIdAsync(request.ItemId);
        if (cart is null)
        {
            throw new KeyNotFoundException($"Cart item with id '{request.ItemId}' was not found.");
        }

        var item = cart.Items.First(i => i.Id == request.ItemId);
        var product = await _productRepository.GetByIdAsync(item.ProductId);
        if (product is null)
        {
            throw new ApplicationException($"Product with id '{item.ProductId}' was not found.");
        }

        if (product.StockQuantity < request.Quantity)
        {
            throw new InvalidOperationException("Insufficient stock quantity for requested product.");
        }

        item.Quantity = request.Quantity;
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
