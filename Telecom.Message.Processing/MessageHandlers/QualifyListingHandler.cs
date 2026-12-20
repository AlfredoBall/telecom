using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Telecom.Data;
using Telecom.Data.Entity.Listing;
using Telecom.Message.Contract;
using Wolverine;

namespace Telecom.Message.Processing.MessageHandlers;

public sealed class QualifyListingHandler(
    TelecomDbContext db,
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
            return;
        }

        // Start a processing run
        var run = new ListingProcessingRun
        {
            DiscoveredListingId = listing.Id,
            Stage = ListingProcessingStage.Qualification,
            Status = ListingProcessingStatus.Running,
            Attempt = 1,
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

        try
        {
            // ─────────────────────────────────────────────────────────────
            // STUBBED AI / RULES LOGIC
            // Replace this block later with a real call to LiteLLM / your AI client
            // ─────────────────────────────────────────────────────────────
            var (isValuable, reasoning, confidence) = await StubQualifyAsync(listing, ct);

            listing.IsDeemedValuable = isValuable;
            listing.AiValuationReasoning = reasoning;

            var previousStatus = listing.Status;
            listing.Status = isValuable ? ListingIntakeStatus.Qualified : ListingIntakeStatus.Rejected;
            listing.StatusChangedAt = DateTime.UtcNow;

            db.ListingStatusHistory.Add(new ListingStatusHistory
            {
                DiscoveredListingId = listing.Id,
                PreviousStatus = previousStatus,
                Status = listing.Status,
                Reason = reasoning,
                ChangedAt = DateTime.UtcNow
            });

            run.Status = ListingProcessingStatus.Succeeded;
            run.OutputSnapshotJson = System.Text.Json.JsonSerializer.Serialize(new
            {
                IsDeemedValuable = isValuable,
                Reasoning = reasoning,
                Confidence = confidence
            });
            run.CompletedAt = DateTime.UtcNow;

            await db.SaveChangesAsync(ct);

            logger.LogInformation(
                "Qualification complete for ListingId={ListingId}. Result={Status}",
                listing.Id, listing.Status);

            // Continue the pipeline only when qualified
            if (isValuable)
            {
                await bus.PublishAsync(new ItemizeListingMessage(
                    listing.Id,
                    command.CorrelationId));
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Qualification failed for ListingId={ListingId}", listing.Id);

            run.Status = ListingProcessingStatus.Failed;
            run.FailureReason = ex.Message;
            run.CompletedAt = DateTime.UtcNow;

            listing.Status = ListingIntakeStatus.Failed;
            listing.StatusChangedAt = DateTime.UtcNow;

            db.ListingStatusHistory.Add(new ListingStatusHistory
            {
                DiscoveredListingId = listing.Id,
                PreviousStatus = ListingIntakeStatus.PendingProcessing, // or whatever it was
                Status = ListingIntakeStatus.Failed,
                Reason = ex.Message,
                ChangedAt = DateTime.UtcNow
            });

            await db.SaveChangesAsync(ct);
            // Optionally rethrow or dead-letter depending on your retry policy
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