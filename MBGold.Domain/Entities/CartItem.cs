using System;
using MBGold.Domain.ValueObjects;

namespace MBGold.Domain.Entities;

public class CartItem
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public Product? Product { get; set; }
    public int Quantity { get; set; }
    public Money UnitPrice { get; set; } = null!;
    public Guid CartId { get; set; }
    public Cart? Cart { get; set; }
}