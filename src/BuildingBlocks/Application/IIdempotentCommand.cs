using MediatR;

namespace BuildingBlocks.Application;

public interface IIdempotentCommand<out TResponse> : IRequest<TResponse>
{
    string IdempotencyKey { get; }
}
