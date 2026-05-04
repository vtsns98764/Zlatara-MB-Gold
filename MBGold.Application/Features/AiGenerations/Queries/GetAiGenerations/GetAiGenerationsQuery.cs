using System.Collections.Generic;
using MediatR;

namespace MBGold.Application.Features.AiGenerations.Queries.GetAiGenerations;

public class GetAiGenerationsQuery : IRequest<IEnumerable<AiGenerationDto>>
{
}