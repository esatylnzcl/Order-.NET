using API.Extensions;
using BuildingBlocks.Application;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Ordering.Application.Commands.CancelOrder;
using Ordering.Application.Commands.PlaceOrder;
using Ordering.Application.Queries.GetOrderById;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly ISender _sender;

    public OrdersController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> PlaceOrder(
        [FromBody] PlaceOrderRequest request,
        CancellationToken cancellationToken)
    {
        var idempotencyKey = HttpContext.Request.Headers["Idempotency-Key"].FirstOrDefault();

        if (string.IsNullOrWhiteSpace(idempotencyKey))
            return BadRequest(new { Error = "Idempotency-Key header is required." });

        var command = request.ToCommand(idempotencyKey);
        var result = await _sender.Send(command, cancellationToken);

        if (result.IsFailure)
            return BadRequest(new { Error = result.Error });

        return CreatedAtAction(
            nameof(GetOrderById),
            new { id = result.Value },
            new { OrderId = result.Value });
    }

    [HttpPost("{id:guid}/cancel")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CancelOrder(
        [FromRoute] Guid id,
        [FromBody] CancelOrderRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CancelOrderCommand
        {
            OrderId = id,
            Reason = request.Reason,
            RowVersion = request.RowVersion
        };

        var result = await _sender.Send(command, cancellationToken);

        if (result.IsFailure)
            return BadRequest(new { Error = result.Error });

        return Ok(new { Message = "Order cancelled successfully." });
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetOrderById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var query = new GetOrderByIdQuery(id);
        var result = await _sender.Send(query, cancellationToken);

        if (result.IsFailure)
            return NotFound(new { Error = result.Error });

        return Ok(result.Value);
    }
}

public sealed record PlaceOrderRequest
{
    public string CustomerName { get; init; } = string.Empty;
    public string CustomerEmail { get; init; } = string.Empty;
    public AddressRequest ShippingAddress { get; init; } = null!;
    public List<OrderItemRequest> Items { get; init; } = new();
}

public sealed record AddressRequest
{
    public string Street { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public string State { get; init; } = string.Empty;
    public string Country { get; init; } = string.Empty;
    public string ZipCode { get; init; } = string.Empty;
}

public sealed record OrderItemRequest
{
    public Guid ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public decimal UnitPrice { get; init; }
    public int Quantity { get; init; }
}

public sealed record CancelOrderRequest
{
    public string Reason { get; init; } = string.Empty;
    public byte[] RowVersion { get; init; } = Array.Empty<byte>();
}
