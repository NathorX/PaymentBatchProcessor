namespace PaymentBatchProcessor.Application.Models;

public record BatchResponse(
    Guid BatchId,
    int TotalCount,
    int SuccessCount,
    int FailureCount,
    IReadOnlyList<PaymentResultResponse> PaymentResults);

public record PaymentResultResponse(
    Guid PaymentId,
    bool Success,
    string? ErrorMessage);
