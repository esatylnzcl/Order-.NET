using System.Text.Json;
using BuildingBlocks.Application;
using BuildingBlocks.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Ordering.Infrastructure.Persistence;

namespace Ordering.Infrastructure.Behaviors;

internal sealed class IdempotencyBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IIdempotentCommand<TResponse>
    where TResponse : Result
{
    private readonly OrderingDbContext _dbContext;

    public IdempotencyBehavior(OrderingDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var existingRequest = await _dbContext.IdempotentRequests
            .FirstOrDefaultAsync(
                i => i.RequestKey == request.IdempotencyKey,
                cancellationToken);

        if (existingRequest != null && existingRequest.CachedResponse != null)
        {
            var cachedResponse = JsonSerializer.Deserialize<TResponse>(existingRequest.CachedResponse);
            return cachedResponse!;
        }

        var response = await next();

        if (existingRequest == null && response.IsSuccess)
        {
            _dbContext.IdempotentRequests.Add(new IdempotentRequest
            {
                Id = Guid.NewGuid(),
                RequestKey = request.IdempotencyKey,
                Name = typeof(TRequest).Name,
                CreatedOnUtc = DateTime.UtcNow,
                CachedResponse = JsonSerializer.Serialize(response, typeof(TResponse))
            });

            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        return response;
    }
}
