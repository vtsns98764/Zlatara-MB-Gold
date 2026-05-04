using System;
using System.Collections.Generic;
using MBGold.Application.Features.Products.Queries.GetProducts;

namespace MBGold.Application.Features.Cart.Queries.GetCart;

public class CartDto
{
    public Guid Id { get; init; }
    public List<CartItemDto> Items { get; init; } = new();
    public MoneyDto TotalAmount { get; init; } = new(0);
}

public class CartItemDto
{
    public Guid Id { get; init; }
    public Guid ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public int Quantity { get; init; }
    public MoneyDto UnitPrice { get; init; } = new(0);
    public MoneyDto TotalPrice { get; init; } = new(0);
}