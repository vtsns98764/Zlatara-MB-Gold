using System;
using MediatR;

namespace MBGold.Application.Features.AiGenerations.Commands.DeleteAiGeneration;

public class DeleteAiGenerationCommand : IRequest
{
    public Guid GenerationId { get; init; }
}