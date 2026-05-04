using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MBGold.Application.Features.Products.Queries.GetProducts;
using MBGold.Domain.Interfaces;
using MediatR;

namespace MBGold.Application.Features.Products.Queries.GetProduct;

public class GetProductQueryHandler : IRequestHandler<GetProductQuery, ProductDetailDto>
{
    private readonly IProductRepository _productRepository;

    public GetProductQueryHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<ProductDetailDto> Handle(GetProductQuery request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.Id);

        if (product is null)
        {
            throw new KeyNotFoundException($"Product with id '{request.Id}' was not found.");
        }

        return new ProductDetailDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = new MoneyDto(product.Price.Amount, product.Price.Currency),
            Material = product.Material.ToString(),
            Category = product.Category?.Name ?? string.Empty,
            Images = string.IsNullOrWhiteSpace(product.PrimaryImageUrl)
                ? Array.Empty<string>()
                : new[] { product.PrimaryImageUrl },
            Status = product.Status.ToString(),
            StockQuantity = product.StockQuantity,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };
    }
}
