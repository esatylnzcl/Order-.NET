using BuildingBlocks.Application;
using BuildingBlocks.Domain;
using Ordering.Domain.Events;
using Ordering.Domain.ValueObjects;

namespace Ordering.Domain.Entities;

public sealed class Order : Entity
{
    private readonly List<OrderItem> _items = new();

    public string CustomerName { get; private set; }
    public string CustomerEmail { get; private set; }
    public Address ShippingAddress { get; private set; }
    public OrderStatus Status { get; private set; }
    public DateTime OrderDate { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();
    
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
    
    public decimal TotalAmount => _items.Sum(item => item.GetTotalPrice());

    private Order() 
    {
        CustomerName = string.Empty;
        CustomerEmail = string.Empty;
        ShippingAddress = null!;
    }

    private Order(string customerName, string customerEmail, Address shippingAddress)
    {
        Id = Guid.NewGuid();
        CustomerName = customerName;
        CustomerEmail = customerEmail;
        ShippingAddress = shippingAddress;
        Status = OrderStatus.Pending;
        OrderDate = DateTime.UtcNow;
    }

    public static Result<Order> Create(string customerName, string customerEmail, Address shippingAddress, List<OrderItem> items)
    {
        if (string.IsNullOrWhiteSpace(customerName))
            return Result.Failure<Order>("Customer name cannot be empty.");
        
        if (string.IsNullOrWhiteSpace(customerEmail))
            return Result.Failure<Order>("Customer email cannot be empty.");
        
        if (!IsValidEmail(customerEmail))
            return Result.Failure<Order>("Customer email is not valid.");
        
        if (shippingAddress == null)
            return Result.Failure<Order>("Shipping address cannot be null.");
        
        if (items == null || items.Count == 0)
            return Result.Failure<Order>("Order must contain at least one item.");

        var order = new Order(customerName, customerEmail, shippingAddress);
        order._items.AddRange(items);
        
        order.RaiseDomainEvent(new OrderPlacedEvent(order.Id, order.TotalAmount));
        
        return Result.Success(order);
    }

    public Result ConfirmOrder()
    {
        if (Status != OrderStatus.Pending)
            return Result.Failure($"Cannot confirm order with status {Status}.");
        
        Status = OrderStatus.Confirmed;
        return Result.Success();
    }

    public Result ShipOrder()
    {
        if (Status != OrderStatus.Confirmed)
            return Result.Failure($"Cannot ship order with status {Status}.");
        
        Status = OrderStatus.Shipped;
        return Result.Success();
    }

    public Result DeliverOrder()
    {
        if (Status != OrderStatus.Shipped)
            return Result.Failure($"Cannot deliver order with status {Status}.");
        
        Status = OrderStatus.Delivered;
        return Result.Success();
    }

    public Result CancelOrder(string reason)
    {
        if (Status == OrderStatus.Delivered)
            return Result.Failure("Cannot cancel a delivered order.");
        
        if (Status == OrderStatus.Cancelled)
            return Result.Failure("Order is already cancelled.");
        
        if (string.IsNullOrWhiteSpace(reason))
            return Result.Failure("Cancellation reason cannot be empty.");

        Status = OrderStatus.Cancelled;
        
        RaiseDomainEvent(new OrderCancelledEvent(Id, reason));
        
        return Result.Success();
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }
}
