using PaymentBatchProcessor.Application.Models;
using PaymentBatchProcessor.Domain.Enums;

namespace PaymentBatchProcessor.Api;

public static class SampleRequests
{
    public static BatchRequest BasicBatch => new(
    [
        new PaymentRequest("VENDOR-100", 250.75m, "USD", PaymentMethod.ACH),
        new PaymentRequest("VENDOR-200", 90.00m, "USD", PaymentMethod.Check),
        new PaymentRequest("VENDOR-300", 150.00m, "EUR", PaymentMethod.CrossBorder)
    ],
    Description: "Sample batch for local testing");
}
