namespace BuildingBlocks.Persistence;

public sealed class IdempotentRequest
{
    public Guid Id { get; set; }
    public string RequestKey { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedOnUtc { get; set; }
    public string? CachedResponse { get; set; }
}
