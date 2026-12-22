using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Telecom.Data;
using Telecom.Data.Entity.Listing;
using Telecom.Contract.Message;
using Telecom.Processing.Services;
using Wolverine;

namespace Telecom.Processing.MessageHandlers;

public sealed class QualifyListingHandler(
    TelecomDbContext db,
    CampaignQuotaService quotaService,
    ILogger<QualifyListingHandler> logger)
{
    public async Task HandleAsync(QualifyListingMessage command, IMessageBus bus, CancellationToken ct)
    {
        logger.LogInformation("Starting qualification for ListingId={ListingId}", command.DiscoveredListingId);

        var listing = await db.DiscoveredListings
            .Include(l => l.SearchCampaign)
            .Include(l => l.StatusHistory)
            .FirstOrDefaultAsync(l => l.Id == command.DiscoveredListingId, ct);

        if (listing is null)
        {
            logger.LogWarning("DiscoveredListing {Id} not found – abandoning", command.DiscoveredListingId);
            return;
        }

        // Idempotency guard
        if (listing.Status is ListingIntakeStatus.Qualified
            or ListingIntakeStatus.Rejected
            or ListingIntakeStatus.Processed)
        {
            logger.LogInformation("Listing {Id} already in terminal status {Status} – skipping",
                listing.Id, listing.Status);
            if (listing.Status == ListingIntakeStatus.Qualified)
            {
                await bus.PublishAsync(new ItemizeListingMessage(
                    listing.Id,
                    command.CorrelationId));
            }
            return;
        }

        await quotaService.ConsumeAsync(
            listing.SearchCampaignId,
            listing.SearchSourceConfigId,
            Telecom.Data.Entity.Campaign.CampaignQuotaMetric.ProcessingRuns,
            1,
            DateTime.UtcNow,
            ct);

        // Start a processing run
        var run = new ListingProcessingRun
        {
            DiscoveredListingId = listing.Id,
            Stage = ListingProcessingStage.Qualification,
            Status = ListingProcessingStatus.Running,
            Attempt = await db.ListingProcessingRuns.CountAsync(
                item => item.DiscoveredListingId == listing.Id &&
                        item.Stage == ListingProcessingStage.Qualification,
                ct) + 1,
            ModelName = "stub-qualification-v1", // later → real LiteLLM model name
            InputSnapshotJson = System.Text.Json.JsonSerializer.Serialize(new
            {
                listing.RawTitle,
                listing.AskingPrice,
                listing.CurrencyCode,
                CampaignInstructions = listing.SearchCampaign.DiscoveryInstructions
            }),
            StartedAt = DateTime.UtcNow
        };
        db.ListingProcessingRuns.Add(run);
        var continuePipeline = false;

        try
        {
            // ─────────────────────────────────────────────────────────────
            // STUBBED AI / RULES LOGIC
            // Replace this block later with a real call to LiteLLM / your AI client
            // ─────────────────────────────────────────────────────────────
            var (isValuable, reasoning, confidence) = await StubQualifyAsync(listing, ct);

            listing.IsDeemedValuable = isValuable;
            listing.AiValuationReasoning = reasoning;

            ListingStatusTransitions.SetStatus(
                db,
                listing,
                isValuable ? ListingIntakeStatus.Qualified : ListingIntakeStatus.Rejected,
                reasoning);

            run.Status = ListingProcessingStatus.Succeeded;
            run.OutputSnapshotJson = System.Text.Json.JsonSerializer.Serialize(new
            {
                IsDeemedValuable = isValuable,
                Reasoning = reasoning,
                Confidence = confidence
            });
            run.CompletedAt = DateTime.UtcNow;

            await db.SaveChangesAsync(ct);
            continuePipeline = isValuable;

            logger.LogInformation(
                "Qualification complete for ListingId={ListingId}. Result={Status}",
                listing.Id, listing.Status);

        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Qualification failed for ListingId={ListingId}", listing.Id);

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

        if (continuePipeline)
        {
            await bus.PublishAsync(new ItemizeListingMessage(
                listing.Id,
                command.CorrelationId));
        }
    }

    // ─────────────────────────────────────────────────────────────────────
    // Temporary stub – replace with real AI call later
    // ─────────────────────────────────────────────────────────────────────
    private static Task<(bool IsValuable, string Reasoning, decimal Confidence)> StubQualifyAsync(
        DiscoveredListing listing, CancellationToken ct)
    {
        // Extremely naive rules for demonstration
        var title = listing.RawTitle?.ToLowerInvariant() ?? "";
        var price = listing.AskingPrice ?? 0m;

        bool looksInteresting =
            title.Contains("lot") ||
            title.Contains("bundle") ||
            title.Contains("collection") ||
            title.Contains("vintage") ||
            price is > 5 and < 400;

        var reasoning = looksInteresting
            ? $"Stub qualification passed. Title contains interesting keywords or price (${price}) is in acceptable range."
            : $"Stub qualification rejected. Title or price (${price}) did not meet basic heuristics.";

        var confidence = looksInteresting ? 0.72m : 0.35m;

        return Task.FromResult((looksInteresting, reasoning, confidence));
    }
}