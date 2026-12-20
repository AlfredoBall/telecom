using System.ComponentModel.DataAnnotations;
using Telecom.Data.Entity.Campaign;
using Telecom.Data.Entity.Listing;

namespace Telecom.Data.Entity.Source;

public sealed class SearchSourceConfig
{
    public int Id { get; set; }
    public int SearchCampaignId { get; set; }
    public SearchCampaign SearchCampaign { get; set; } = null!;

    public int SourceProviderId { get; set; }
    public SourceProvider SourceProvider { get; set; } = null!;

    public bool IsEnabled { get; set; } = true;

    [MaxLength(2048)]
    public string? SearchEndpoint { get; set; }

    public string? SearchInstructions { get; set; }
    public string? ConfigurationJson { get; set; }

    public ICollection<DiscoveredListing> DiscoveredListings { get; set; } = new List<DiscoveredListing>();
    public ICollection<CampaignQuota> Quotas { get; set; } = new List<CampaignQuota>();
}
