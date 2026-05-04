using System;
using MBGold.Domain.Enums;
using MBGold.Domain.ValueObjects;

namespace MBGold.Domain.Entities;

public class Product
{
    public Guid Id { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Money Price { get; set; } = null!;
    public Material Material { get; set; }
    public Category? Category { get; set; }
    public Guid CategoryId { get; set; }
    public string PrimaryImageUrl { get; set; } = string.Empty;
    public string AiJewelryImageUrl => PrimaryImageUrl;
    public ProductStatus Status { get; set; }
    public int StockQuantity { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}