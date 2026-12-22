using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Telecom.Data;
using Telecom.Data.Entity.Listing;
using Telecom.Contract.Message;
using Telecom.Processing.Services;

namespace Telecom.Processing.MessageHandlers;

public sealed class ValuateListingHandler(
    TelecomDbContext db,
    CampaignQuotaService quotaService,
    ILogger<ValuateListingHandler> logger)
{
    public async Task HandleAsync(ValuateListingMessage command, CancellationToken ct)
    {
        logger.LogInformation("Starting valuation for ListingId={ListingId}", command.DiscoveredListingId);

        var listing = await db.DiscoveredListings
            .Include(l => l.ItemizedProducts)
            .ThenInclude(i => i.InventoryProduct)
            .FirstOrDefaultAsync(l => l.Id == command.DiscoveredListingId, ct);

        if (listing is null)
        {
            logger.LogWarning("DiscoveredListing {Id} not found", command.DiscoveredListingId);
            return;
        }

        if (await db.ListingProcessingRuns.AnyAsync(
                item => item.DiscoveredListingId == listing.Id &&
                        item.Stage == ListingProcessingStage.Valuation &&
                        item.Status == ListingProcessingStatus.Succeeded,
                ct))
        {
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
            Stage = ListingProcessingStage.Valuation,
            Status = ListingProcessingStatus.Running,
            Attempt = await db.ListingProcessingRuns.CountAsync(
                item => item.DiscoveredListingId == listing.Id &&
                        item.Stage == ListingProcessingStage.Valuation,
                ct) + 1,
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
            ListingStatusTransitions.SetStatus(
                db,
                listing,
                ListingIntakeStatus.Processed,
                "Listing valuation completed.");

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
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Valuation failed for ListingId={ListingId}", listing.Id);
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
    }
}