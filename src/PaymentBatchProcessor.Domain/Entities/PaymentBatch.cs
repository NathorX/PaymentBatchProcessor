namespace PaymentBatchProcessor.Domain.Entities;

public class PaymentBatch
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public IReadOnlyList<Payment> Payments { get; init; } = [];
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public string? Description { get; init; }
}
