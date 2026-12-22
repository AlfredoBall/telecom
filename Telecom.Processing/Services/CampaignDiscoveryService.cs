using Microsoft.EntityFrameworkCore;
using Telecom.Data;
using Telecom.Data.Entity.Listing;
using Telecom.Data.Entity.Campaign;
using Telecom.Contract.Message;
using Telecom.Contract.AI;
using Telecom.Contract.Record;
using Telecom.Processing.Mappings;
using Wolverine;

namespace Telecom.Processing.Services;

public sealed class CampaignDiscoveryService(
    TelecomDbContext db,
    IListingDiscoveryAgent discoveryAgent,
    IMessageBus messageBus,
    ContractEntityMapper mapper,
    CampaignQuotaService quotaService)
{
    public async Task<IReadOnlyList<DiscoveredListing>> DiscoverAsync(
        int campaignId,
        string? correlationId,
        CancellationToken cancellationToken)
    {
        var campaign = await db.SearchCampaigns
            .Include(item => item.Targets)
            .Include(item => item.SearchSources)
                .ThenInclude(source => source.SourceProvider)
            .SingleOrDefaultAsync(item => item.Id == campaignId, cancellationToken)
            ?? throw new KeyNotFoundException($"Search campaign {campaignId} was not found.");

        if (!campaign.IsActive)
        {
            throw new InvalidOperationException($"Search campaign {campaignId} is inactive.");
        }

        var sources = campaign.SearchSources
            .Where(source => source.IsEnabled && source.SourceProvider.IsEnabled)
            .ToArray();

        if (sources.Length == 0)
        {
            throw new InvalidOperationException(
                $"Search campaign {campaignId} has no enabled search sources.");
        }

        var sourceProviderIds = sources
            .Select(source => source.SourceProviderId)
            .Distinct()
            .ToArray();
        var existingListings = await db.DiscoveredListings
            .AsNoTracking()
            .Where(listing => sourceProviderIds.Contains(
                listing.SearchSourceConfig.SourceProviderId))
            .Select(listing => new
            {
                listing.SearchSourceConfig.SourceProviderId,
                listing.ExternalListingId,
                listing.ListingUrl
            })
            .ToArrayAsync(cancellationToken);
        var listingIdentities = existingListings
            .Select(listing => GetIdentity(
                listing.SourceProviderId,
                listing.ExternalListingId,
                listing.ListingUrl))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var discovered = new List<(DiscoveredListing Listing, string SourceCode)>();
        var runStartedAt = DateTime.UtcNow;

        foreach (var source in sources)
        {
            foreach (var target in campaign.Targets)
            {
                await quotaService.ConsumeAsync(
                    campaign.Id,
                    source.Id,
                    CampaignQuotaMetric.SearchRequests,
                    1,
                    runStartedAt,
                    cancellationToken);

                var results = await discoveryAgent.SearchAsync(
                    mapper.ToRecord(campaign),
                    mapper.ToRecord(target),
                    mapper.ToRecord(source),
                    cancellationToken);

                foreach (var result in results)
                {
                    if (!listingIdentities.Add(GetIdentity(
                            source.SourceProviderId,
                            result.ExternalListingId,
                            result.ListingUrl)))
                    {
                        continue;
                    }

                    discovered.Add((
                        MapListing(result, campaign.Id, source.Id, mapper),
                        source.SourceProvider.Code));
                }
            }
        }

        foreach (var sourceGroup in discovered.GroupBy(item => item.Listing.SearchSourceConfigId))
        {
            await quotaService.ConsumeAsync(
                campaign.Id,
                sourceGroup.Key,
                CampaignQuotaMetric.CandidateListings,
                sourceGroup.Count(),
                runStartedAt,
                cancellationToken);
        }

        db.DiscoveredListings.AddRange(discovered.Select(item => item.Listing));
        db.ListingStatusHistory.AddRange(discovered.Select(item => new ListingStatusHistory
        {
            DiscoveredListing = item.Listing,
            PreviousStatus = null,
            Status = ListingIntakeStatus.Discovered,
            Reason = "Listing discovered by campaign search.",
            ChangedAt = runStartedAt
        }));
        await db.SaveChangesAsync(cancellationToken);

        var messageCorrelationId = correlationId ?? Guid.NewGuid().ToString("N");
        foreach (var (listing, sourceCode) in discovered)
        {
            await messageBus.PublishAsync(new CandidateListingMessage(
                listing.Id,
                sourceCode,
                listing.ExternalListingId,
                messageCorrelationId));
        }

        return discovered.Select(item => item.Listing).ToArray();
    }

    private static DiscoveredListing MapListing(
        DiscoveredListingRecord record,
        int campaignId,
        int sourceId,
        ContractEntityMapper mapper)
    {
        var listing = mapper.ToEntity(record);
        listing.SearchCampaignId = campaignId;
        listing.SearchSourceConfigId = sourceId;
        listing.Status = ListingIntakeStatus.Discovered;
        return listing;
    }

    private static string GetIdentity(
        int sourceProviderId,
        string? externalListingId,
        string listingUrl)
    {
        if (!string.IsNullOrWhiteSpace(externalListingId))
        {
            return $"provider:{sourceProviderId}:id:{externalListingId.Trim()}";
        }

        if (!Uri.TryCreate(listingUrl, UriKind.Absolute, out var uri))
        {
            throw new InvalidOperationException(
                $"Listing URL '{listingUrl}' is not an absolute URI.");
        }

        var path = uri.AbsolutePath.TrimEnd('/');
        var builder = new UriBuilder(uri)
        {
            Fragment = string.Empty,
            Path = string.IsNullOrEmpty(path) ? "/" : path
        };
        var normalized = builder.Uri;
        var canonicalPath = normalized.AbsolutePath.TrimEnd('/');
        var canonicalUrl = string.Concat(
            normalized.GetLeftPart(UriPartial.Authority),
            canonicalPath,
            normalized.Query);
        return $"provider:{sourceProviderId}:url:{canonicalUrl}";
    }
}
