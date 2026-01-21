using BuildingBlocks.Application;
using MediatR;
using Ordering.Application.Interfaces;
using Ordering.Domain.Entities;
using Ordering.Domain.ValueObjects;

namespace Ordering.Application.Commands.PlaceOrder;

public sealed class PlaceOrderCommandHandler : IRequestHandler<PlaceOrderCommand, Result<Guid>>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IUnitOfWork _unitOfWork;

    public PlaceOrderCommandHandler(
        IOrderRepository orderRepository,
        IUnitOfWork unitOfWork)
    {
        _orderRepository = orderRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(PlaceOrderCommand request, CancellationToken cancellationToken)
    {
        var addressResult = Address.Create(
            request.ShippingAddress.Street,
            request.ShippingAddress.City,
            request.ShippingAddress.State,
            request.ShippingAddress.Country,
            request.ShippingAddress.ZipCode);

        if (addressResult.IsFailure)
            return Result.Failure<Guid>(addressResult.Error);

        var orderItemsResults = request.Items
            .Select(item => OrderItem.Create(
                item.ProductId,
                item.ProductName,
                item.UnitPrice,
                item.Quantity))
            .ToList();

        var failedItem = orderItemsResults.FirstOrDefault(r => r.IsFailure);
        if (failedItem != null)
            return Result.Failure<Guid>(failedItem.Error);

        var orderItems = orderItemsResults.Select(r => r.Value).ToList();

        var orderResult = Order.Create(
            request.CustomerName,
            request.CustomerEmail,
            addressResult.Value,
            orderItems);

        if (orderResult.IsFailure)
            return Result.Failure<Guid>(orderResult.Error);

        await _orderRepository.AddAsync(orderResult.Value, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(orderResult.Value.Id);
    }
}
