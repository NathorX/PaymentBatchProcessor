using PaymentBatchProcessor.Domain.Entities;

namespace PaymentBatchProcessor.Domain.Interfaces;

public interface IBatchRepository
{
    Task SaveAsync(PaymentBatch batch, CancellationToken cancellationToken = default);
    Task<PaymentBatch?> GetByIdAsync(Guid batchId, CancellationToken cancellationToken = default);
    Task<IEnumerable<PaymentBatch>> GetAllAsync(CancellationToken cancellationToken = default);
}
