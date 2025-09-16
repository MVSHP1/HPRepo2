namespace OrderSummary.Domain.Entities;

public sealed class OrderSummary
{
    public Guid OrderId { get; init; }
    public int LineCount { get; init; }
    public decimal Total { get; init; }
    public string Currency { get; init; } = "USD";
    public DateTime LastUpdatedUtc { get; init; } = DateTime.UtcNow;
}