using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MBGold.Domain.Interfaces;
using MediatR;

namespace MBGold.Application.Features.AiGenerations.Queries.GetAiGenerations;

public class GetAiGenerationsQueryHandler : IRequestHandler<GetAiGenerationsQuery, IEnumerable<AiGenerationDto>>
{
    private readonly IAiGenerationRepository _aiGenerationRepository;

    public GetAiGenerationsQueryHandler(IAiGenerationRepository aiGenerationRepository)
    {
        _aiGenerationRepository = aiGenerationRepository;
    }

    public async Task<IEnumerable<AiGenerationDto>> Handle(GetAiGenerationsQuery request, CancellationToken cancellationToken)
    {
        var generations = await _aiGenerationRepository.GetAllAsync();

        return generations
            .OrderByDescending(generation => generation.CreatedAt)
            .Select(generation => new AiGenerationDto
            {
                Id = generation.Id,
                UserImageUrl = generation.UserImageUrl,
                JewelryImageUrl = generation.JewelryImageUrl,
                GeneratedImageUrl = generation.GeneratedImageUrl,
                ModelName = generation.ModelName,
                CreatedAt = generation.CreatedAt
            })
            .ToList();
    }
}