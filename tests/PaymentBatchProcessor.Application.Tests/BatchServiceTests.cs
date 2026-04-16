using Moq;
using PaymentBatchProcessor.Application.Models;
using PaymentBatchProcessor.Application.Services;
using PaymentBatchProcessor.Domain.Enums;
using PaymentBatchProcessor.Domain.Interfaces;
using Xunit;

namespace PaymentBatchProcessor.Application.Tests;

public class BatchServiceTests
{
    [Fact]
    public async Task ProcessBatchAsync_ReturnsExpectedCounts()
    {
        var paymentProcessor = new Mock<IPaymentProcessor>();
        paymentProcessor
            .Setup(x => x.ProcessAsync(It.IsAny<Domain.Entities.Payment>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Domain.Entities.Payment p, CancellationToken _) => p.Amount > 100);

        var repository = new Mock<IBatchRepository>();
        repository
            .Setup(x => x.SaveAsync(It.IsAny<Domain.Entities.PaymentBatch>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var service = new BatchService(paymentProcessor.Object, repository.Object);

        var request = new BatchRequest(
            Payments:
            [
                new PaymentRequest("V001", 250, "USD", PaymentMethod.ACH),
                new PaymentRequest("V002", 50, "USD", PaymentMethod.Check)
            ]);

        var result = await service.ProcessBatchAsync(request);

        Assert.Equal(2, result.TotalCount);
        Assert.Equal(1, result.SuccessCount);
        Assert.Equal(1, result.FailureCount);
        Assert.Contains(result.PaymentResults, r => !r.Success && r.ErrorMessage is not null);
    }
}
