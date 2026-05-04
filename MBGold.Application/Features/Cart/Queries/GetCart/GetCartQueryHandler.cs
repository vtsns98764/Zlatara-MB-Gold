using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MBGold.Domain.Interfaces;
using MediatR;

namespace MBGold.Application.Features.Cart.Queries.GetCart;

public class GetCartQueryHandler : IRequestHandler<GetCartQuery, CartDto>
{
    private readonly ICartRepository _cartRepository;

    public GetCartQueryHandler(ICartRepository cartRepository)
    {
        _cartRepository = cartRepository;
    }

    public async Task<CartDto> Handle(GetCartQuery request, CancellationToken cancellationToken)
    {
        var cart = await _cartRepository.GetByIdWithItemsAsync(request.CartId);
        if (cart is null)
        {
            return new CartDto
            {
                Id = request.CartId,
                Items = [],
                TotalAmount = new(0)
            };
        }

        var items = cart.Items.Select(item => new CartItemDto
        {
            Id = item.Id,
            ProductId = item.ProductId,
            ProductName = item.Product?.Name ?? string.Empty,
            Quantity = item.Quantity,
            UnitPrice = new(item.UnitPrice.Amount, item.UnitPrice.Currency),
            TotalPrice = new(item.UnitPrice.Amount * item.Quantity, item.UnitPrice.Currency)
        }).ToList();

        var currency = items.FirstOrDefault()?.UnitPrice.Currency ?? "RSD";
        var totalAmount = items.Sum(item => item.TotalPrice.Amount);

        return new CartDto
        {
            Id = cart.Id,
            Items = items,
            TotalAmount = new(totalAmount, currency)
        };
    }
}