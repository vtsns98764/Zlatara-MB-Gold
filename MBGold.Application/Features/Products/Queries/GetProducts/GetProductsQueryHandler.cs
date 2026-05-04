using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MBGold.Domain.Interfaces;
using MediatR;

namespace MBGold.Application.Features.Products.Queries.GetProducts;

public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, GetProductsQueryResult>
{
    private readonly IProductRepository _productRepository;

    public GetProductsQueryHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<GetProductsQueryResult> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize < 1 ? 20 : request.PageSize;

        var hasSearch = !string.IsNullOrWhiteSpace(request.SearchTerm);
        var hasFilters = !string.IsNullOrWhiteSpace(request.Category)
                         || request.MinPrice.HasValue
                         || request.MaxPrice.HasValue
                         || request.Material.HasValue;

        var products = hasSearch
            ? await _productRepository.SearchAsync(request.SearchTerm!)
            : hasFilters
                ? await _productRepository.FilterAsync(
                    request.Category ?? string.Empty,
                    request.MinPrice,
                    request.MaxPrice,
                    request.Material)
                : await _productRepository.GetAllAsync();

        var projected = products
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = new MoneyDto(p.Price.Amount, p.Price.Currency),
                Material = p.Material.ToString(),
                    Category = p.Category?.Name ?? string.Empty,
                    CategoryId = p.CategoryId.ToString(),
                Images = string.IsNullOrWhiteSpace(p.PrimaryImageUrl)
                    ? Array.Empty<string>()
                    : new[] { p.PrimaryImageUrl },
                Status = p.Status.ToString(),
                StockQuantity = p.StockQuantity
            })
            .ToList();

        var totalCount = projected.Count;
        var pagedItems = projected
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return new GetProductsQueryResult
        {
            Items = pagedItems,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }
}
