using Telecom.Contract.Record;

namespace Telecom.Contract.AI;

public interface IListingDiscoveryAgent
{
    Task<IReadOnlyList<DiscoveredListingRecord>> SearchAsync(
        SearchCampaignRecord campaign,
        SearchTargetRecord target,
        SearchSourceRecord source,
        CancellationToken cancellationToken);
}
