using Riok.Mapperly.Abstractions;
using Telecom.Contract.Record;
using Telecom.Data.Entity.Campaign;
using Telecom.Data.Entity.Listing;
using Telecom.Data.Entity.Source;

namespace Telecom.Processing.Mappings;

[Mapper]
public partial class ContractEntityMapper
{
    [MapperIgnoreSource(nameof(SearchCampaign.IsActive))]
    [MapperIgnoreSource(nameof(SearchCampaign.CreatedAt))]
    [MapperIgnoreSource(nameof(SearchCampaign.Targets))]
    [MapperIgnoreSource(nameof(SearchCampaign.SearchSources))]
    [MapperIgnoreSource(nameof(SearchCampaign.DiscoveredListings))]
    [MapperIgnoreSource(nameof(SearchCampaign.Quotas))]
    public partial SearchCampaignRecord ToRecord(SearchCampaign entity);

    [MapperIgnoreSource(nameof(SearchTarget.SearchCampaignId))]
    [MapperIgnoreSource(nameof(SearchTarget.SearchCampaign))]
    public partial SearchTargetRecord ToRecord(SearchTarget entity);

    [MapperIgnoreSource(nameof(SearchSourceConfig.SearchCampaignId))]
    [MapperIgnoreSource(nameof(SearchSourceConfig.SearchCampaign))]
    [MapperIgnoreSource(nameof(SearchSourceConfig.IsEnabled))]
    [MapperIgnoreSource(nameof(SearchSourceConfig.SearchEndpoint))]
    [MapperIgnoreSource(nameof(SearchSourceConfig.ConfigurationJson))]
    [MapperIgnoreSource(nameof(SearchSourceConfig.DiscoveredListings))]
    [MapperIgnoreSource(nameof(SearchSourceConfig.Quotas))]
    [MapProperty("SourceProvider.Code", nameof(SearchSourceRecord.SourceProviderCode))]
    public partial SearchSourceRecord ToRecord(SearchSourceConfig entity);

    [MapperIgnoreTarget(nameof(DiscoveredListing.Id))]
    [MapperIgnoreTarget(nameof(DiscoveredListing.SearchCampaignId))]
    [MapperIgnoreTarget(nameof(DiscoveredListing.SearchCampaign))]
    [MapperIgnoreTarget(nameof(DiscoveredListing.SearchSourceConfigId))]
    [MapperIgnoreTarget(nameof(DiscoveredListing.SearchSourceConfig))]
    [MapperIgnoreTarget(nameof(DiscoveredListing.PostedAt))]
    [MapperIgnoreTarget(nameof(DiscoveredListing.EndsAt))]
    [MapperIgnoreTarget(nameof(DiscoveredListing.Status))]
    [MapperIgnoreTarget(nameof(DiscoveredListing.StatusChangedAt))]
    [MapperIgnoreTarget(nameof(DiscoveredListing.ContactEmail))]
    [MapperIgnoreTarget(nameof(DiscoveredListing.ContactPhone))]
    [MapperIgnoreTarget(nameof(DiscoveredListing.DirectMessageUrl))]
    [MapperIgnoreTarget(nameof(DiscoveredListing.IsDeemedValuable))]
    [MapperIgnoreTarget(nameof(DiscoveredListing.AiValuationReasoning))]
    [MapperIgnoreTarget(nameof(DiscoveredListing.TotalEstimatedResaleValue))]
    [MapperIgnoreTarget(nameof(DiscoveredListing.DiscoveredAt))]
    [MapperIgnoreTarget(nameof(DiscoveredListing.Media))]
    [MapperIgnoreTarget(nameof(DiscoveredListing.ItemizedProducts))]
    [MapperIgnoreTarget(nameof(DiscoveredListing.StatusHistory))]
    [MapperIgnoreTarget(nameof(DiscoveredListing.ProcessingRuns))]
    [MapperIgnoreTarget(nameof(DiscoveredListing.Valuations))]
    [MapperIgnoreTarget(nameof(DiscoveredListing.ListingDrafts))]
    [MapperIgnoreTarget(nameof(DiscoveredListing.CraigslistDetails))]
    [MapperIgnoreTarget(nameof(DiscoveredListing.EbayDetails))]
    [MapperIgnoreTarget(nameof(DiscoveredListing.PurchaseOrders))]
    public partial DiscoveredListing ToEntity(DiscoveredListingRecord record);
}
