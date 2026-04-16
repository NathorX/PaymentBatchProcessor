using PaymentBatchProcessor.Application.Interfaces;
using PaymentBatchProcessor.Application.Models;
using PaymentBatchProcessor.Domain.Entities;
using PaymentBatchProcessor.Domain.Interfaces;

namespace PaymentBatchProcessor.Application.Services;

public class BatchService : IBatchService
{
    private readonly IPaymentProcessor _paymentProcessor;
    private readonly IBatchRepository _batchRepository;

    public BatchService(IPaymentProcessor paymentProcessor, IBatchRepository batchRepository)
    {
        _paymentProcessor = paymentProcessor;
        _batchRepository = batchRepository;
    }

    public async Task<BatchResponse> ProcessBatchAsync(BatchRequest request, CancellationToken cancellationToken = default)
    {
        var payments = request.Payments.Select(p => new Payment
        {
            VendorId = p.VendorId,
            Amount = p.Amount,
            Currency = p.Currency,
            Method = p.Method
        }).ToList();

        var batch = new PaymentBatch
        {
            Payments = payments,
            Description = request.Description
        };

        // Run payment processing in parallel while preserving per-payment result tracking.
        await Parallel.ForEachAsync(payments, cancellationToken, async (payment, ct) =>
        {
            payment.MarkProcessing();
            var success = await _paymentProcessor.ProcessAsync(payment, ct);

            if (success)
            {
                payment.MarkProcessed();
            }
            else
            {
                payment.MarkFailed("Payment processor rejected this transaction.");
            }
        });

        await _batchRepository.SaveAsync(batch, cancellationToken);

        var results = payments.Select(p => new PaymentResultResponse(
            PaymentId: p.Id,
            Success: p.Status == Domain.Enums.PaymentStatus.Processed,
            ErrorMessage: p.ErrorMessage)).ToList();

        var successCount = results.Count(r => r.Success);
        var failureCount = results.Count - successCount;

        return new BatchResponse(
            BatchId: batch.Id,
            TotalCount: results.Count,
            SuccessCount: successCount,
            FailureCount: failureCount,
            PaymentResults: results);
    }
}
