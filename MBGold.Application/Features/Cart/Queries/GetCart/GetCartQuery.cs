using System;
using MediatR;

namespace MBGold.Application.Features.Cart.Queries.GetCart;

public class GetCartQuery : IRequest<CartDto>
{
    public Guid CartId { get; init; }
}