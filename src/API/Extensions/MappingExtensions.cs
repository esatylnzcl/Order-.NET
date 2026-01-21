using API.Controllers;
using Ordering.Application.Commands.PlaceOrder;

namespace API.Extensions;

public static class MappingExtensions
{
    public static PlaceOrderCommand ToCommand(this PlaceOrderRequest request, string idempotencyKey)
    {
        return new PlaceOrderCommand
        {
            IdempotencyKey = idempotencyKey,
            CustomerName = request.CustomerName,
            CustomerEmail = request.CustomerEmail,
            ShippingAddress = new PlaceOrderAddressDto
            {
                Street = request.ShippingAddress.Street,
                City = request.ShippingAddress.City,
                State = request.ShippingAddress.State,
                Country = request.ShippingAddress.Country,
                ZipCode = request.ShippingAddress.ZipCode
            },
            Items = request.Items.Select(item => new PlaceOrderItemDto
            {
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                UnitPrice = item.UnitPrice,
                Quantity = item.Quantity
            }).ToList()
        };
    }
}
