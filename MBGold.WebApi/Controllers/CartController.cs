using FluentValidation;
using MBGold.Application.Features.Cart.Commands.AddToCart;
using MBGold.Application.Features.Cart.Commands.RemoveFromCart;
using MBGold.Application.Features.Cart.Commands.UpdateCartItem;
using MBGold.Application.Features.Cart.Queries.GetCart;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace MBGold.WebApi.Controllers;

[ApiController]
[Route("api/cart")]
[Produces("application/json")]
public class CartController : ControllerBase
{
    private readonly IMediator _mediator;

    public CartController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{cartId:guid}")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetCart(Guid cartId)
    {
        try
        {
            var result = await _mediator.Send(new GetCartQuery { CartId = cartId });
            return Ok(new { data = result });
        }
        catch (Exception ex)
        {
            return CreateErrorResponse(ex);
        }
    }

    [HttpPost("items")]
    [ProducesResponseType(typeof(object), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(object), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AddToCart([FromBody] AddToCartRequest request)
    {
        try
        {
            var cartId = request.CartId ?? Guid.NewGuid();

            var command = new AddToCartCommand
            {
                CartId = cartId,
                ProductId = request.ProductId,
                Quantity = request.Quantity
            };

            await _mediator.Send(command);

            return Created($"/api/cart/{cartId}", new { data = new { cartId } });
        }
        catch (Exception ex)
        {
            return CreateErrorResponse(ex);
        }
    }

    [HttpPut("items/{itemId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(object), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateCartItem(Guid itemId, [FromBody] UpdateCartItemRequest request)
    {
        try
        {
            await _mediator.Send(new UpdateCartItemCommand
            {
                ItemId = itemId,
                Quantity = request.Quantity
            });

            return NoContent();
        }
        catch (Exception ex)
        {
            return CreateErrorResponse(ex);
        }
    }

    [HttpDelete("items/{itemId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RemoveFromCart(Guid itemId)
    {
        try
        {
            await _mediator.Send(new RemoveFromCartCommand { ItemId = itemId });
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

public class AddToCartRequest
{
    public Guid? CartId { get; init; }
    public Guid ProductId { get; init; }
    public int Quantity { get; init; }
}

public class UpdateCartItemRequest
{
    public int Quantity { get; init; }
}
