using System;
using MBGold.Application.Features.Products.Queries.GetProducts;

namespace MBGold.Application.Features.Products.Queries.GetProduct;

public class ProductDetailDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public MoneyDto Price { get; init; } = new(0);
    public string Material { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public string[] Images { get; init; } = Array.Empty<string>();
    public string Status { get; init; } = string.Empty;
    public int StockQuantity { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
}
