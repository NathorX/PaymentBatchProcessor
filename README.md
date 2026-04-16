# PaymentBatchProcessor

A clean-room .NET 8 portfolio project that simulates enterprise payment batch processing with a layered architecture, parallel execution, and test coverage.

## Why This Project

This project demonstrates practical engineering skills often used in financial/payment systems:

- Domain-driven design with clear boundaries
- Parallel batch processing with deterministic result tracking
- Separation of concerns across API, application, domain, and infrastructure layers
- Unit testing with xUnit and Moq

## Architecture

- `PaymentBatchProcessor.Api`: HTTP interface (minimal API)
- `PaymentBatchProcessor.Application`: use cases and orchestration
- `PaymentBatchProcessor.Domain`: entities, enums, interfaces
- `PaymentBatchProcessor.Infrastructure`: in-memory repository and payment processor implementation
- `PaymentBatchProcessor.Application.Tests`: unit tests

## Tech Stack

- .NET 8
- ASP.NET Core Minimal API
- xUnit
- Moq

## Getting Started

### Prerequisites

- .NET 8 SDK

### Run the API

```powershell
cd "c:\Users\NHerrmann\Downloads\New folder\PaymentBatchProcessor"
dotnet run --project src/PaymentBatchProcessor.Api
```

Default local URL from launch settings:

- `http://localhost:5142`

### Health Check

```powershell
curl http://localhost:5142/health
```

Expected response:

```json
{"status":"ok"}
```

## API

### POST /batches/process

Processes a payment batch and returns per-payment results.

Sample request:

```json
{
  "payments": [
    {
      "vendorId": "VENDOR-100",
      "amount": 250.75,
      "currency": "USD",
      "method": 0
    },
    {
      "vendorId": "VENDOR-200",
      "amount": 90.00,
      "currency": "USD",
      "method": 1
    },
    {
      "vendorId": "VENDOR-300",
      "amount": 150.00,
      "currency": "EUR",
      "method": 3
    }
  ],
  "description": "Sample batch for local testing"
}
```

`method` enum values:

- `0`: ACH
- `1`: Check
- `2`: Wire
- `3`: CrossBorder

Sample curl:

```powershell
curl -X POST http://localhost:5142/batches/process \
  -H "Content-Type: application/json" \
  -d '{"payments":[{"vendorId":"VENDOR-100","amount":250.75,"currency":"USD","method":0},{"vendorId":"VENDOR-200","amount":90.0,"currency":"USD","method":1}],"description":"Interview demo batch"}'
```

Sample response shape:

```json
{
  "batchId": "5e53f5fd-5f57-466b-9329-9fe6f1f88c31",
  "totalCount": 2,
  "successCount": 1,
  "failureCount": 1,
  "paymentResults": [
    {
      "paymentId": "2b801214-7388-40f7-9eb2-c7239c71ee95",
      "success": true,
      "errorMessage": null
    },
    {
      "paymentId": "7e47ad68-f88b-4bd3-a54d-45df74dbf3de",
      "success": false,
      "errorMessage": "Payment processor rejected this transaction."
    }
  ]
}
```

## Test

```powershell
cd "c:\Users\NHerrmann\Downloads\New folder\PaymentBatchProcessor"
dotnet test PaymentBatchProcessor.sln
```

## Design Notes

- Processing is parallelized in the application service using `Parallel.ForEachAsync`.
- Infrastructure uses in-memory implementations to keep the project self-contained and recruiter-friendly.
- Failure rules in `SimulatedPaymentProcessor` are intentionally deterministic for predictable tests and demos.

## Portfolio Enhancement Ideas

- Add persistent storage (SQL Server or PostgreSQL)
- Add idempotency keys and replay protection
- Add retry policy (Polly) for external gateway calls
- Add OpenTelemetry traces and structured logging
- Add integration tests with Testcontainers
