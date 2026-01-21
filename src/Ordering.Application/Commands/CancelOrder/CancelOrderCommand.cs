using BuildingBlocks.Application;
using MediatR;

namespace Ordering.Application.Commands.CancelOrder;

public sealed record CancelOrderCommand : IRequest<Result>
{
    public Guid OrderId { get; init; }
    public string Reason { get; init; } = string.Empty;
    public byte[] RowVersion { get; init; } = Array.Empty<byte>();
}
