using System;
using MediatR;

namespace MBGold.Application.Features.Cart.Commands.RemoveFromCart;

public class RemoveFromCartCommand : IRequest
{
    public Guid ItemId { get; init; }
}
