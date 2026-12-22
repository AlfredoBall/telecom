using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Telecom.Data;
using Telecom.Data.Entity.Listing;
using Telecom.Contract.Message;
using Telecom.Processing.Services;
using Wolverine;

namespace Telecom.Processing.MessageHandlers;

public sealed class ItemizeListingHandler(
    TelecomDbContext db,
    CampaignQuotaService quotaService,
    ILogger<ItemizeListingHandler> logger)
{
    public async Task HandleAsync(ItemizeListingMessage command, IMessageBus bus, CancellationToken ct)
    {
        logger.LogInformation("Starting itemization for ListingId={ListingId}", command.DiscoveredListingId);

        var listing = await db.DiscoveredListings
            .Include(l => l.Media)
            .Include(l => l.ItemizedProducts)
            .FirstOrDefaultAsync(l => l.Id == command.DiscoveredListingId, ct);

        if (listing is null)
        {
            logger.LogWarning("DiscoveredListing {Id} not found", command.DiscoveredListingId);
            return;
        }

        if (listing.Status != ListingIntakeStatus.Qualified &&
            listing.Status != ListingIntakeStatus.PendingProcessing &&
            listing.Status != ListingIntakeStatus.Failed)
        {
            logger.LogInformation("Listing {Id} is in status {Status} – skipping itemization",
                listing.Id, listing.Status);
            return;
        }

        if (await db.ListingProcessingRuns.AnyAsync(
                run => run.DiscoveredListingId == listing.Id &&
                       run.Stage == ListingProcessingStage.Itemization &&
                       run.Status == ListingProcessingStatus.Succeeded,
                ct))
        {
            await bus.PublishAsync(new ValuateListingMessage(
                listing.Id,
                command.CorrelationId));
            return;
        }

        await quotaService.ConsumeAsync(
            listing.SearchCampaignId,
            listing.SearchSourceConfigId,
            Telecom.Data.Entity.Campaign.CampaignQuotaMetric.ProcessingRuns,
            1,
            DateTime.UtcNow,
            ct);

        var run = new ListingProcessingRun
        {
            DiscoveredListingId = listing.Id,
            Stage = ListingProcessingStage.Itemization,
            Status = ListingProcessingStatus.Running,
            Attempt = await db.ListingProcessingRuns.CountAsync(
                item => item.DiscoveredListingId == listing.Id &&
                        item.Stage == ListingProcessingStage.Itemization,
                ct) + 1,
            ModelName = "stub-itemization-v1",
            InputSnapshotJson = System.Text.Json.JsonSerializer.Serialize(new
            {
                listing.RawTitle,
                listing.RawDescription,
                MediaCount = listing.Media.Count
            }),
            StartedAt = DateTime.UtcNow
        };
        db.ListingProcessingRuns.Add(run);

        try
        {
            // ── STUB: pretend we identified a couple of products ──────────
            // In real life this will call an image + text model via LiteLLM
            // and map results to InventoryProduct records.

            var stubItems = new[]
            {
                new
                {
                    Name = "Assorted Vintage Item (stub)",
                    Confidence = 0.68m,
                    Quantity = 1,
                    FromImage = listing.Media.Any()
                }
            };

            foreach (var item in stubItems)
            {
                // For the stub we create a placeholder InventoryProduct if none exists.
                // Real code will look up or create against the catalog.
                var product = await db.InventoryProducts
                    .FirstOrDefaultAsync(p => p.ProductNumber == "STUB-001", ct);

                if (product is null)
                {
                    product = new Telecom.Data.Entity.Inventory.InventoryProduct
                    {
                        ProductNumber = "STUB-001",
                        Description = "Stub product created during itemization",
                        Price = 25.00m,
                        BaselineMaxPurchasePrice = 12.00m,
                        IsIndividuallyListable = true,
                        CurrencyCode = "USD"
                    };
                    db.InventoryProducts.Add(product);
                    await db.SaveChangesAsync(ct); // need the Id
                }

                var itemized = new ItemizedProduct
                {
                    DiscoveredListingId = listing.Id,
                    InventoryProductId = product.Id,
                    GuessedProductName = item.Name,
                    Quantity = item.Quantity,
                    IdentificationConfidence = item.Confidence,
                    InferredFromImage = item.FromImage,
                    BaselineMaxPurchasePriceSnapshot = product.BaselineMaxPurchasePrice,
                    LotCostAdjustmentFactor = 1.0m,
                    EstimatedUnitCost = product.BaselineMaxPurchasePrice,
                    IsPricedSeparately = true
                };

                db.ItemizedProducts.Add(itemized);
            }

            ListingStatusTransitions.SetStatus(
                db,
                listing,
                ListingIntakeStatus.Processing,
                "Listing itemization completed; valuation is pending.");

            run.Status = ListingProcessingStatus.Succeeded;
            run.OutputSnapshotJson = System.Text.Json.JsonSerializer.Serialize(stubItems);
            run.CompletedAt = DateTime.UtcNow;

            await db.SaveChangesAsync(ct);

            logger.LogInformation("Itemization complete for ListingId={ListingId}", listing.Id);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Itemization failed for ListingId={ListingId}", listing.Id);

            run.Status = ListingProcessingStatus.Failed;
            run.FailureReason = ex.Message;
            run.CompletedAt = DateTime.UtcNow;

            ListingStatusTransitions.SetStatus(
                db,
                listing,
                ListingIntakeStatus.Failed,
                ex.Message);

            await db.SaveChangesAsync(ct);
            throw;
        }

        await bus.PublishAsync(new ValuateListingMessage(
            listing.Id,
            command.CorrelationId));
    }
}