using PaymentBatchProcessor.Application.Interfaces;
using PaymentBatchProcessor.Application.Models;
using PaymentBatchProcessor.Application.Services;
using PaymentBatchProcessor.Domain.Interfaces;
using PaymentBatchProcessor.Infrastructure.Repositories;
using PaymentBatchProcessor.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IBatchRepository, InMemoryBatchRepository>();
builder.Services.AddSingleton<IPaymentProcessor, SimulatedPaymentProcessor>();
builder.Services.AddScoped<IBatchService, BatchService>();

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapPost("/batches/process", async (BatchRequest request, IBatchService batchService, CancellationToken cancellationToken) =>
{
    if (request.Payments.Count == 0)
    {
        return Results.BadRequest(new { error = "At least one payment is required." });
    }

    var result = await batchService.ProcessBatchAsync(request, cancellationToken);
    return Results.Ok(result);
});

app.Run();
