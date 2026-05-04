using MBGold.Domain.Enums;
using MediatR;

namespace MBGold.Application.Features.Products.Queries.GetProducts;

public class GetProductsQuery : IRequest<GetProductsQueryResult>
{
    public string? SearchTerm { get; init; }
    public string? Category { get; init; }
    public decimal? MinPrice { get; init; }
    public decimal? MaxPrice { get; init; }
    public Material? Material { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}
