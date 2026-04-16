using PaymentBatchProcessor.Application.Models;

namespace PaymentBatchProcessor.Application.Interfaces;

public interface IBatchService
{
    Task<BatchResponse> ProcessBatchAsync(BatchRequest request, CancellationToken cancellationToken = default);
}
