using System;
using System.Collections.Generic;

namespace MBGold.Application.Features.Products.Queries.GetProducts;

public class ProductDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public MoneyDto Price { get; init; } = new(0);
    public string Material { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public string CategoryId { get; init; } = string.Empty;
    public string[] Images { get; init; } = Array.Empty<string>();
    public string Status { get; init; } = string.Empty;
    public int StockQuantity { get; init; }
}

public class MoneyDto
{
    public MoneyDto(decimal amount, string currency = "RSD")
    {
        Amount = amount;
        Currency = currency;
    }

    public decimal Amount { get; init; }
    public string Currency { get; init; }
}

public class GetProductsQueryResult
{
    public IEnumerable<ProductDto> Items { get; init; } = Array.Empty<ProductDto>();
    public int TotalCount { get; init; }
    public int Page { get; init; }
    public int PageSize { get; init; }
}
