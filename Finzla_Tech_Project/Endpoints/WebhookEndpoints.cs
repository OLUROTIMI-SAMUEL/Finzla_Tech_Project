using Finzla_Tech_Project.Data;
using Finzla_Tech_Project.Models;
using Microsoft.EntityFrameworkCore;

namespace Finzla_Tech_Project.Endpoints
{
    public static class WebhookEndpoints
    {

        public static void MapWebhookEndpoints(this WebApplication app)
        {
            app.MapPost("/webhooks/transactions", async (
                TransactionRequest request,
                AppDbContext db) =>
            {
                // ── 1. Validate ────────────────────────────────────────────
                if (string.IsNullOrWhiteSpace(request.ExternalTransactionId))
                    return Results.BadRequest("ExternalTransactionId is required.");

                // ── 2. Idempotency Check ───────────────────────────────────
                var existing = await db.Transactions
                    .Include(t => t.DerivedRecord)
                    .FirstOrDefaultAsync(t => t.ExternalTransactionId == request.ExternalTransactionId);

                if (existing is not null)
                {
                    // Already processed — return the existing derived record
                    return Results.Ok(new TransactionResponse
                    {
                        ExternalTransactionId = existing.ExternalTransactionId,
                        Currency = existing.Currency,
                        Amount = existing.Amount,
                        FeeAmount = existing.DerivedRecord!.FeeAmount,
                        RiskFlag = existing.DerivedRecord!.RiskFlag,
                        ProcessedAt = existing.DerivedRecord!.ProcessedAt,
                        Status = "Duplicate"
                    });
                }

                // ── 3. Store Transaction ───────────────────────────────────
                var transaction = new Transaction
                {
                    ExternalTransactionId = request.ExternalTransactionId,
                    Currency = request.Currency,
                    Amount = request.Amount,
                    Description = request.Description,
                    CreatedAt = DateTime.UtcNow
                };

                db.Transactions.Add(transaction);
                await db.SaveChangesAsync(); // Save first to get the generated Id

                // ── 4. Derived Computation ─────────────────────────────────
                var fee = Math.Round(transaction.Amount * 0.015m, 4); // 1.5% fee
                var riskFlag = transaction.Amount switch
                {
                    > 10000 => "High",
                    > 1000 => "Medium",
                    _ => "Low"
                };

                var derived = new DerivedRecord
                {
                    TransactionId = transaction.Id,
                    FeeAmount = fee,
                    RiskFlag = riskFlag,
                    ProcessedAt = DateTime.UtcNow
                };

                db.DerivedRecords.Add(derived);
                await db.SaveChangesAsync();

                // ── 5. Return Structured Response ─────────────────────────
                return Results.Created($"/webhooks/transactions/{transaction.Id}", new TransactionResponse
                {
                    ExternalTransactionId = transaction.ExternalTransactionId,
                    Currency = transaction.Currency,
                    Amount = transaction.Amount,
                    FeeAmount = derived.FeeAmount,
                    RiskFlag = derived.RiskFlag,
                    ProcessedAt = derived.ProcessedAt,
                    Status = "Created"
                });
            })
            .WithName("PostTransaction")
            .WithOpenApi();
        }

    }
}

