using System;
using System.Threading;
using System.Threading.Tasks;
using MBGold.Domain.Entities;
using MBGold.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using MediatR;

namespace MBGold.Application.Features.AiGenerations.Commands.GenerateAiImage;

public class GenerateAiImageCommandHandler : IRequestHandler<GenerateAiImageCommand, GenerateAiImageResult>
{
    private readonly IAiService _aiService;
    private readonly IAiGenerationRepository _aiGenerationRepository;
    private readonly ILogger<GenerateAiImageCommandHandler> _logger;

    public GenerateAiImageCommandHandler(
        IAiService aiService,
        IAiGenerationRepository aiGenerationRepository,
        ILogger<GenerateAiImageCommandHandler> logger)
    {
        _aiService = aiService;
        _aiGenerationRepository = aiGenerationRepository;
        _logger = logger;
    }

    public async Task<GenerateAiImageResult> Handle(GenerateAiImageCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.UserImageUrl) || string.IsNullOrWhiteSpace(request.JewelryImageUrl))
        {
            throw new ApplicationException("User image and jewelry image are required.");
        }

        var generatedImageUrl = await _aiService.GenerateJewelryImageAsync(
            request.UserImageUrl,
            request.JewelryImageUrl,
            request.JewelryModel);

        var generation = new AiGeneration
        {
            Id = Guid.NewGuid(),
            UserImageUrl = request.UserImageUrl,
            JewelryImageUrl = request.JewelryImageUrl,
            GeneratedImageUrl = generatedImageUrl,
            ModelName = request.JewelryModel,
            CreatedAt = DateTime.UtcNow
        };

        await _aiGenerationRepository.AddAsync(generation);
        await _aiGenerationRepository.SaveChangesAsync();

        _logger.LogInformation("AI generation saved with id {GenerationId}.", generation.Id);

        return new GenerateAiImageResult
        {
            Id = generation.Id,
            GeneratedImageUrl = generatedImageUrl
        };
    }
}