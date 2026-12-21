using Telecom.Data.Entity.Campaign;
using Telecom.Data.Entity.Source;
using Telecom.Provider.Client.AI;
using Telecom.Message.Processing.Test.Seeding;

namespace Telecom.Message.Processing.Test.Mocks;

public sealed class MockListingDiscoveryAgent : IListingDiscoveryAgent
{
    public Task<IReadOnlyList<DiscoveredListingDraft>> SearchAsync(
        SearchCampaign campaign,
        SearchTarget target,
        SearchSourceConfig source,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(PanasonicCampaignSeed.MockAiSearchResults(target));
    }
}
