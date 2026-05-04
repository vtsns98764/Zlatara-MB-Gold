using System;
using MediatR;

namespace MBGold.Application.Features.Cart.Commands.UpdateCartItem;

public class UpdateCartItemCommand : IRequest
{
    public Guid ItemId { get; init; }
    public int Quantity { get; init; }
}
