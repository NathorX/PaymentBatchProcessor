using PaymentBatchProcessor.Domain.Entities;
using PaymentBatchProcessor.Domain.Enums;
using PaymentBatchProcessor.Domain.Interfaces;

namespace PaymentBatchProcessor.Infrastructure.Services;

/// <summary>
/// Simulates payment execution to model success/failure and demonstrate retry-safe flow.
/// In a real system, this would call an external payment gateway.
/// </summary>
public class SimulatedPaymentProcessor : IPaymentProcessor
{
    public Task<bool> ProcessAsync(Payment payment, CancellationToken cancellationToken = default)
    {
        if (payment.Amount <= 0)
        {
            return Task.FromResult(false);
        }

        // Example deterministic failure rule to demonstrate error handling paths.
        if (payment.Method == PaymentMethod.CrossBorder && payment.Currency == "USD")
        {
            return Task.FromResult(false);
        }

        return Task.FromResult(true);
    }
}
