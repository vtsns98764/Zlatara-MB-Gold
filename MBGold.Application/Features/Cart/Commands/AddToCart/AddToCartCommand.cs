using System;
using MediatR;

namespace MBGold.Application.Features.Cart.Commands.AddToCart;

public class AddToCartCommand : IRequest
{
    public Guid? CartId { get; init; }
    public Guid ProductId { get; init; }
    public int Quantity { get; init; }
}
