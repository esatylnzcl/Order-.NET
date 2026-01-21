using BuildingBlocks.Application;

namespace Ordering.Domain.Entities;

public sealed class OrderItem
{
    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }
    public string ProductName { get; private set; }
    public decimal UnitPrice { get; private set; }
    public int Quantity { get; private set; }

    private OrderItem()
    {
        ProductName = string.Empty;
    }

    private OrderItem(Guid productId, string productName, decimal unitPrice, int quantity)
    {
        Id = Guid.NewGuid();
        ProductId = productId;
        ProductName = productName;
        UnitPrice = unitPrice;
        Quantity = quantity;
    }

    public static Result<OrderItem> Create(Guid productId, string productName, decimal unitPrice, int quantity)
    {
        if (productId == Guid.Empty)
            return Result.Failure<OrderItem>("ProductId cannot be empty.");
        
        if (string.IsNullOrWhiteSpace(productName))
            return Result.Failure<OrderItem>("ProductName cannot be empty.");
        
        if (unitPrice <= 0)
            return Result.Failure<OrderItem>("UnitPrice must be greater than zero.");
        
        if (quantity <= 0)
            return Result.Failure<OrderItem>("Quantity must be greater than zero.");

        return Result.Success(new OrderItem(productId, productName, unitPrice, quantity));
    }

    public decimal GetTotalPrice() => UnitPrice * Quantity;
}
