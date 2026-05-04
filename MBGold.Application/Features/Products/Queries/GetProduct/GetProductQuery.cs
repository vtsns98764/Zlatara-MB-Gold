using System;
using MediatR;

namespace MBGold.Application.Features.Products.Queries.GetProduct;

public class GetProductQuery : IRequest<ProductDetailDto>
{
    public Guid Id { get; init; }
}
