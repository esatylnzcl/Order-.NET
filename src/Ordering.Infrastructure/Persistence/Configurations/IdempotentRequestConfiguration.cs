using BuildingBlocks.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ordering.Infrastructure.Persistence.Configurations;

internal sealed class IdempotentRequestConfiguration : IEntityTypeConfiguration<IdempotentRequest>
{
    public void Configure(EntityTypeBuilder<IdempotentRequest> builder)
    {
        builder.ToTable("IdempotentRequests");

        builder.HasKey(i => i.Id);

        builder.Property(i => i.RequestKey)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(i => i.Name)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(i => i.CreatedOnUtc)
            .IsRequired();

        builder.Property(i => i.CachedResponse);

        builder.HasIndex(i => i.RequestKey)
            .IsUnique();
    }
}
