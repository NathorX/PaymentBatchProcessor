using PaymentBatchProcessor.Domain.Entities;

namespace PaymentBatchProcessor.Domain.Interfaces;

public interface IPaymentProcessor
{
    Task<bool> ProcessAsync(Payment payment, CancellationToken cancellationToken = default);
}
