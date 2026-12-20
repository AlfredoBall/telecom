using System.ComponentModel.DataAnnotations;
using Telecom.Data.Entity.Listing;

namespace Telecom.Data.Entity.Source;

public sealed class ListingSourceConfig
{
    public int Id { get; set; }
    public int SourceProviderId { get; set; }
    public SourceProvider SourceProvider { get; set; } = null!;

    public bool IsEnabled { get; set; } = true;

    [MaxLength(3)]
    public string CurrencyCode { get; set; } = "USD";

    public string? ListingInstructions { get; set; }
    public string? ConfigurationJson { get; set; }

    public ICollection<MarketplaceListingDraft> ListingDrafts { get; set; } = new List<MarketplaceListingDraft>();
}
