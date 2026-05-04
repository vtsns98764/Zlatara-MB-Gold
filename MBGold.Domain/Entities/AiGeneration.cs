using System;

namespace MBGold.Domain.Entities;

public class AiGeneration
{
    public Guid Id { get; set; }
    public string UserImageUrl { get; set; } = string.Empty;
    public string JewelryImageUrl { get; set; } = string.Empty;
    public string GeneratedImageUrl { get; set; } = string.Empty;
    public string? GeneratedImagePublicId { get; set; }
    public string ModelName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}