using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Telecom.Data;
using Telecom.Data.Entity.Listing;
using Telecom.Message.Contract;

namespace Telecom.Message.Processing.MessageHandlers;

public sealed class ValuateListingHandler(
    TelecomDbContext db,
    ILogger<ValuateListingHandler> logger)
{
    public async Task HandleAsync(ValuateListingMessage command, CancellationToken ct)
    {
        logger.LogInformation("Starting valuation for ListingId={ListingId}", command.DiscoveredListingId);

        var listing = await db.DiscoveredListings
            .Include(l => l.ItemizedProducts)
            .ThenInclude(i => i.InventoryProduct)
            .FirstOrDefaultAsync(l => l.Id == command.DiscoveredListingId, ct);

        if (listing is null) return;

        var run = new ListingProcessingRun
        {
            DiscoveredListingId = listing.Id,
            Stage = ListingProcessingStage.Valuation,
            Status = ListingProcessingStatus.Running,
            Attempt = 1,
            ModelName = "stub-valuation-v1",
            StartedAt = DateTime.UtcNow
        };
        db.ListingProcessingRuns.Add(run);

        try
        {
            // Extremely simple stub valuation
            decimal totalResale = 0m;
            foreach (var item in listing.ItemizedProducts)
            {
                var unitValue = item.InventoryProduct?.Price ?? 20m;
                item.EstimatedUnitResaleValue = unitValue;
                totalResale += unitValue * item.Quantity;
            }

            listing.TotalEstimatedResaleValue = totalResale;

            var valuation = new ListingValuation
            {
                DiscoveredListingId = listing.Id,
                EstimatedResaleValue = totalResale,
                Confidence = 0.55m,
                CurrencyCode = listing.CurrencyCode,
                Reasoning = "Stub valuation based on inventory catalog prices.",
                EstimatedAt = DateTime.UtcNow
            };
            db.ListingValuations.Add(valuation);

            run.Status = ListingProcessingStatus.Succeeded;
            run.CompletedAt = DateTime.UtcNow;
            run.OutputSnapshotJson = System.Text.Json.JsonSerializer.Serialize(new { totalResale });

            await db.SaveChangesAsync(ct);

            logger.LogInformation(
                "Valuation complete for ListingId={ListingId}. EstimatedResale={Value}",
                listing.Id, totalResale);

            // Later: publish GenerateListingDraftMessage if desired
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Valuation failed for ListingId={ListingId}", listing.Id);
            run.Status = ListingProcessingStatus.Failed;
            run.FailureReason = ex.Message;
            run.CompletedAt = DateTime.UtcNow;
            await db.SaveChangesAsync(ct);
        }
    }
}