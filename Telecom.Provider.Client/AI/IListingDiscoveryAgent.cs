using Telecom.Data.Entity.Campaign;
using Telecom.Data.Entity.Source;

namespace Telecom.Provider.Client.AI;

public interface IListingDiscoveryAgent
{
    Task<IReadOnlyList<DiscoveredListingDraft>> SearchAsync(
        SearchCampaign campaign,
        SearchTarget target,
        SearchSourceConfig source,
        CancellationToken cancellationToken);
}
