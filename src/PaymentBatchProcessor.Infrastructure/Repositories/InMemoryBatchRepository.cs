using PaymentBatchProcessor.Domain.Entities;
using PaymentBatchProcessor.Domain.Interfaces;

namespace PaymentBatchProcessor.Infrastructure.Repositories;

public class InMemoryBatchRepository : IBatchRepository
{
    private readonly Dictionary<Guid, PaymentBatch> _batches = [];
    private readonly SemaphoreSlim _lock = new(1, 1);

    public async Task SaveAsync(PaymentBatch batch, CancellationToken cancellationToken = default)
    {
        await _lock.WaitAsync(cancellationToken);
        try
        {
            _batches[batch.Id] = batch;
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<PaymentBatch?> GetByIdAsync(Guid batchId, CancellationToken cancellationToken = default)
    {
        await _lock.WaitAsync(cancellationToken);
        try
        {
            return _batches.TryGetValue(batchId, out var batch) ? batch : null;
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<IEnumerable<PaymentBatch>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await _lock.WaitAsync(cancellationToken);
        try
        {
            return _batches.Values.ToList();
        }
        finally
        {
            _lock.Release();
        }
    }
}
