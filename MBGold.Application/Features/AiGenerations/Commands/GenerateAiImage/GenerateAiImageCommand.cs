using System;
using MediatR;

namespace MBGold.Application.Features.AiGenerations.Commands.GenerateAiImage;

public class GenerateAiImageCommand : IRequest<GenerateAiImageResult>
{
    public string UserImageUrl { get; init; } = string.Empty;
    public string JewelryImageUrl { get; init; } = string.Empty;
    public string JewelryModel { get; init; } = string.Empty;
}

public class GenerateAiImageResult
{
    public Guid Id { get; init; }
    public string GeneratedImageUrl { get; init; } = string.Empty;
}