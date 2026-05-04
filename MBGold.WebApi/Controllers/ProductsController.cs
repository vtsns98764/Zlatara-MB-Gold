using FluentValidation;
using MBGold.Application.Features.Products.Queries.GetProduct;
using MBGold.Application.Features.Products.Queries.GetProducts;
using MBGold.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace MBGold.WebApi.Controllers;

[ApiController]
[Route("api/products")]
[Produces("application/json")]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetProducts(
        [FromQuery] string? search,
        [FromQuery] string? category,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] Material? material,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        try
        {
            var query = new GetProductsQuery
            {
                SearchTerm = search,
                Category = category,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                Material = material,
                Page = page,
                PageSize = pageSize
            };

            var result = await _mediator.Send(query);
            return Ok(new { data = result });
        }
        catch (Exception ex)
        {
            return CreateErrorResponse(ex);
        }
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetProduct(Guid id)
    {
        try
        {
            var result = await _mediator.Send(new GetProductQuery { Id = id });
            return Ok(new { data = result });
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
            ValidationException validationException => (
                StatusCodes.Status400BadRequest,
                "Bad Request",
                "Validation failed.",
                validationException.Errors
                    .GroupBy(error => error.PropertyName)
                    .ToDictionary(group => group.Key, group => group.Select(error => error.ErrorMessage).ToArray())),
            KeyNotFoundException => (
                StatusCodes.Status404NotFound,
                "Not Found",
                exception.Message,
                new Dictionary<string, string[]>()),
            InvalidOperationException => (
                StatusCodes.Status409Conflict,
                "Conflict",
                exception.Message,
                new Dictionary<string, string[]>()),
            ApplicationException => (
                StatusCodes.Status400BadRequest,
                "Bad Request",
                exception.Message,
                new Dictionary<string, string[]>()),
            _ => (
                StatusCodes.Status500InternalServerError,
                "Internal Server Error",
                "An unexpected error occurred.",
                new Dictionary<string, string[]>())
        };

        var payload = new
        {
            type = $"https://httpstatuses.com/{status}",
            title,
            status,
            detail,
            errors
        };

        return StatusCode(status, payload);
    }
}
