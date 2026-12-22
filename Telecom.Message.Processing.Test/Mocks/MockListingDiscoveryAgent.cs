using Telecom.Contract.AI;
using Telecom.Contract.Record;
using Telecom.Processing.Test.Seeding;

namespace Telecom.Processing.Test.Mocks;

public sealed class MockListingDiscoveryAgent : IListingDiscoveryAgent
{
    public Task<IReadOnlyList<DiscoveredListingRecord>> SearchAsync(
        SearchCampaignRecord campaign,
        SearchTargetRecord target,
        SearchSourceRecord source,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var results = PanasonicCampaignSeed.MockAiSearchResults(target);
        return Task.FromResult<IReadOnlyList<DiscoveredListingRecord>>(
            results.Concat(results).ToArray());
    }
}
