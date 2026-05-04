using System;

namespace MBGold.Application.Features.AiGenerations.Queries.GetAiGenerations;

public class AiGenerationDto
{
    public Guid Id { get; set; }
    public string UserImageUrl { get; set; } = string.Empty;
    public string JewelryImageUrl { get; set; } = string.Empty;
    public string GeneratedImageUrl { get; set; } = string.Empty;
    public string ModelName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}