using BuildingBlocks.Application;

namespace Ordering.Application.Commands.PlaceOrder;

public sealed record PlaceOrderCommand : IIdempotentCommand<Result<Guid>>
{
    public string IdempotencyKey { get; init; } = string.Empty;
    public string CustomerName { get; init; } = string.Empty;
    public string CustomerEmail { get; init; } = string.Empty;
    public PlaceOrderAddressDto ShippingAddress { get; init; } = null!;
    public List<PlaceOrderItemDto> Items { get; init; } = new();
}

public sealed record PlaceOrderAddressDto
{
    public string Street { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public string State { get; init; } = string.Empty;
    public string Country { get; init; } = string.Empty;
    public string ZipCode { get; init; } = string.Empty;
}

public sealed record PlaceOrderItemDto
{
    public Guid ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public decimal UnitPrice { get; init; }
    public int Quantity { get; init; }
}
