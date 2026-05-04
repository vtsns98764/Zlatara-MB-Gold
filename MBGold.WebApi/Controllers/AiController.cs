using MBGold.Application.Features.AiGenerations.Commands.DeleteAiGeneration;
using MBGold.Application.Features.AiGenerations.Commands.GenerateAiImage;
using MBGold.Application.Features.AiGenerations.Queries.GetAiGenerations;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace MBGold.WebApi.Controllers;

[ApiController]
[Route("api/ai")]
[Produces("application/json")]
public class AiController : ControllerBase
{
    private readonly IMediator _mediator;

    public AiController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("generate")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Generate([FromBody] GenerateAiImageCommand command)
    {
        try
        {
            var result = await _mediator.Send(command);
            return Ok(new
            {
                data = new
                {
                    id = result.Id,
                    generatedImageUrl = result.GeneratedImageUrl
                }
            });
        }
        catch (Exception ex)
        {
            return CreateErrorResponse(ex);
        }
    }

    [HttpGet("generations")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetGenerations()
    {
        try
        {
            var result = await _mediator.Send(new GetAiGenerationsQuery());
            return Ok(new { data = result });
        }
        catch (Exception ex)
        {
            return CreateErrorResponse(ex);
        }
    }

    [HttpDelete("generations/{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteGeneration(Guid id)
    {
        try
        {
            await _mediator.Send(new DeleteAiGenerationCommand { GenerationId = id });
            return NoContent();
        }
        catch (Exception ex)
        {
            return CreateErrorResponse(ex);
        }
    }

    private IActionResult CreateErrorResponse(Exception exception)
    {
        var (status, title, detail, errors) = exception switch
        {
            ApplicationException => (
                StatusCodes.Status400BadRequest,
                "Bad Request",
                exception.Message,
                new Dictionary<string, string[]>()),
            KeyNotFoundException => (
                StatusCodes.Status404NotFound,
                "Not Found",
                exception.Message,
                new Dictionary<string, string[]>()),
            _ => (
                StatusCodes.Status500InternalServerError,
                "Internal Server Error",
                "An unexpected error occurred.",
                new Dictionary<string, string[]>()),
        };

        return StatusCode(status, new
        {
            type = $"https://httpstatuses.com/{status}",
            title,
            status,
            detail,
            errors
        });
    }
}