using BuildingBlocks.Application;
using BuildingBlocks.Application.Exceptions;
using MediatR;
using Ordering.Application.Interfaces;

namespace Ordering.Application.Commands.CancelOrder;

public sealed class CancelOrderCommandHandler : IRequestHandler<CancelOrderCommand, Result>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CancelOrderCommandHandler(
        IOrderRepository orderRepository,
        IUnitOfWork unitOfWork)
    {
        _orderRepository = orderRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(CancelOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken);

        if (order is null)
            return Result.Failure("Order not found.");

        if (!order.RowVersion.SequenceEqual(request.RowVersion))
            return Result.Failure("Order has been modified by another user. Please refresh and try again.");

        var cancelResult = order.CancelOrder(request.Reason);
        
        if (cancelResult.IsFailure)
            return cancelResult;

        _orderRepository.Update(order);

        try
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (ConcurrencyException ex)
        {
            return Result.Failure(ex.Message);
        }
    }
}
