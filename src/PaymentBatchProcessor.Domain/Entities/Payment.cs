using PaymentBatchProcessor.Domain.Enums;

namespace PaymentBatchProcessor.Domain.Entities;

public class Payment
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string VendorId { get; init; }
    public decimal Amount { get; init; }
    public string Currency { get; init; } = "USD";
    public PaymentMethod Method { get; init; }
    public PaymentStatus Status { get; private set; } = PaymentStatus.Pending;
    public string? ErrorMessage { get; private set; }
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;

    public void MarkProcessing() => Status = PaymentStatus.Processing;

    public void MarkProcessed() => Status = PaymentStatus.Processed;

    public void MarkFailed(string reason)
    {
        Status = PaymentStatus.Failed;
        ErrorMessage = reason;
    }
}
