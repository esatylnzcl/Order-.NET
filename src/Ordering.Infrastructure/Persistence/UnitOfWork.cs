using BuildingBlocks.Application;
using BuildingBlocks.Application.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Ordering.Infrastructure.Persistence;

internal sealed class UnitOfWork : IUnitOfWork
{
    private readonly OrderingDbContext _dbContext;

    public UnitOfWork(OrderingDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConcurrencyException(
                "The record was modified by another user. Please refresh and try again.");
        }
    }
}
