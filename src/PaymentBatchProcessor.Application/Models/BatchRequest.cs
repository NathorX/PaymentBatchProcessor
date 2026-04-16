using PaymentBatchProcessor.Domain.Enums;

namespace PaymentBatchProcessor.Application.Models;

public record BatchRequest(
    IReadOnlyList<PaymentRequest> Payments,
    string? Description = null);

public record PaymentRequest(
    string VendorId,
    decimal Amount,
    string Currency,
    PaymentMethod Method);
