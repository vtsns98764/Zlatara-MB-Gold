using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MBGold.Domain.Entities;
using MBGold.Domain.Interfaces;
using MediatR;
using DomainCart = MBGold.Domain.Entities.Cart;

namespace MBGold.Application.Features.Cart.Commands.AddToCart;

public class AddToCartCommandHandler : IRequestHandler<AddToCartCommand>
{
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;

    public AddToCartCommandHandler(ICartRepository cartRepository, IProductRepository productRepository)
    {
        _cartRepository = cartRepository;
        _productRepository = productRepository;
    }

    public async Task Handle(AddToCartCommand request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.ProductId);
        if (product is null)
        {
            throw new ApplicationException($"Product with id '{request.ProductId}' was not found.");
        }

        if (product.StockQuantity < request.Quantity)
        {
            throw new InvalidOperationException("Insufficient stock quantity for requested product.");
        }

        var cart = request.CartId.HasValue
            ? await _cartRepository.GetByIdWithItemsAsync(request.CartId.Value)
            : null;

        var isNewCart = cart is null;
        cart ??= new DomainCart
        {
            Id = request.CartId ?? Guid.NewGuid(),
            CreatedAt = DateTime.UtcNow,
            Items = new()
        };

        var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == request.ProductId);
        if (existingItem is not null)
        {
            var updatedQuantity = existingItem.Quantity + request.Quantity;
            if (product.StockQuantity < updatedQuantity)
            {
                throw new InvalidOperationException("Insufficient stock quantity for requested product.");
            }

            existingItem.Quantity = updatedQuantity;
        }
        else
        {
            cart.Items.Add(new CartItem
            {
                Id = Guid.NewGuid(),
                CartId = cart.Id,
                ProductId = product.Id,
                Quantity = request.Quantity,
                UnitPrice = product.Price
            });
        }

        cart.UpdatedAt = DateTime.UtcNow;

        if (isNewCart)
        {
            await _cartRepository.AddAsync(cart);
        }
        else
        {
            await _cartRepository.UpdateAsync(cart);
        }

        await _cartRepository.SaveChangesAsync();
    }
}
