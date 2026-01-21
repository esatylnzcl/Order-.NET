using BuildingBlocks.Persistence;
using Microsoft.EntityFrameworkCore;
using Ordering.Domain.Entities;
using Ordering.Infrastructure.Persistence.Interceptors;

namespace Ordering.Infrastructure.Persistence;

internal sealed class OrderingDbContext : DbContext
{
    private readonly ConvertDomainEventsToOutboxMessagesInterceptor _outboxInterceptor;

    public OrderingDbContext(
        DbContextOptions<OrderingDbContext> options,
        ConvertDomainEventsToOutboxMessagesInterceptor outboxInterceptor)
        : base(options)
    {
        _outboxInterceptor = outboxInterceptor;
    }

    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();
    public DbSet<IdempotentRequest> IdempotentRequests => Set<IdempotentRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(OrderingDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.AddInterceptors(_outboxInterceptor);
        base.OnConfiguring(optionsBuilder);
    }
}
