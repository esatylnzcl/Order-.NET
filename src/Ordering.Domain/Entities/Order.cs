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

    public static Order Create(string customerName, string customerEmail, Address shippingAddress, List<OrderItem> items)
    {
        if (string.IsNullOrWhiteSpace(customerName))
            throw new ArgumentException("Customer name cannot be empty.", nameof(customerName));
        
        if (string.IsNullOrWhiteSpace(customerEmail))
            throw new ArgumentException("Customer email cannot be empty.", nameof(customerEmail));
        
        if (!IsValidEmail(customerEmail))
            throw new ArgumentException("Customer email is not valid.", nameof(customerEmail));
        
        if (shippingAddress == null)
            throw new ArgumentNullException(nameof(shippingAddress), "Shipping address cannot be null.");
        
        if (items == null || items.Count == 0)
            throw new ArgumentException("Order must contain at least one item.", nameof(items));

        var order = new Order(customerName, customerEmail, shippingAddress);
        order._items.AddRange(items);
        
        order.RaiseDomainEvent(new OrderPlacedEvent(order.Id, order.TotalAmount));
        
        return order;
    }

    public void ConfirmOrder()
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException($"Cannot confirm order with status {Status}.");
        
        Status = OrderStatus.Confirmed;
    }

    public void ShipOrder()
    {
        if (Status != OrderStatus.Confirmed)
            throw new InvalidOperationException($"Cannot ship order with status {Status}.");
        
        Status = OrderStatus.Shipped;
    }

    public void DeliverOrder()
    {
        if (Status != OrderStatus.Shipped)
            throw new InvalidOperationException($"Cannot deliver order with status {Status}.");
        
        Status = OrderStatus.Delivered;
    }

    public void CancelOrder(string reason)
    {
        if (Status == OrderStatus.Delivered)
            throw new InvalidOperationException("Cannot cancel a delivered order.");
        
        if (Status == OrderStatus.Cancelled)
            throw new InvalidOperationException("Order is already cancelled.");
        
        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Cancellation reason cannot be empty.", nameof(reason));

        Status = OrderStatus.Cancelled;
        
        RaiseDomainEvent(new OrderCancelledEvent(Id, reason));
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
