using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MBGold.Domain.Interfaces;
using MediatR;

namespace MBGold.Application.Features.AiGenerations.Commands.DeleteAiGeneration;

public class DeleteAiGenerationCommandHandler : IRequestHandler<DeleteAiGenerationCommand>
{
    private readonly IAiGenerationRepository _aiGenerationRepository;

    public DeleteAiGenerationCommandHandler(IAiGenerationRepository aiGenerationRepository)
    {
        _aiGenerationRepository = aiGenerationRepository;
    }

    public async Task Handle(DeleteAiGenerationCommand request, CancellationToken cancellationToken)
    {
        var generation = await _aiGenerationRepository.GetByIdAsync(request.GenerationId);
        if (generation is null)
        {
            throw new KeyNotFoundException($"AI generation with id '{request.GenerationId}' was not found.");
        }

        await _aiGenerationRepository.DeleteAsync(generation);
        await _aiGenerationRepository.SaveChangesAsync();
    }
}