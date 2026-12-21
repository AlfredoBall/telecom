using Microsoft.EntityFrameworkCore;
using Telecom.Data;
using Telecom.Data.Entity.Listing;
using Telecom.Message.Contract;
using Telecom.Provider.Client.AI;
using Wolverine;

namespace Telecom.Message.Processing.Services;

public sealed class CampaignDiscoveryService(
    TelecomDbContext db,
    IListingDiscoveryAgent discoveryAgent,
    IMessageBus messageBus)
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

        var discovered = new List<(DiscoveredListing Listing, string SourceCode)>();

        foreach (var source in sources)
        {
            foreach (var target in campaign.Targets)
            {
                var results = await discoveryAgent.SearchAsync(
                    campaign,
                    target,
                    source,
                    cancellationToken);

                foreach (var result in results)
                {
                    discovered.Add((
                        new DiscoveredListing
                        {
                            SearchCampaignId = campaign.Id,
                            SearchSourceConfigId = source.Id,
                            ListingUrl = result.ListingUrl,
                            ExternalListingId = result.ExternalListingId,
                            RawTitle = result.RawTitle,
                            RawDescription = result.RawDescription,
                            AskingPrice = result.AskingPrice,
                            CurrencyCode = result.CurrencyCode,
                            SellerName = result.SellerName,
                            Status = ListingIntakeStatus.Discovered
                        },
                        source.SourceProvider.Code));
                }
            }
        }

        db.DiscoveredListings.AddRange(discovered.Select(item => item.Listing));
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
}
