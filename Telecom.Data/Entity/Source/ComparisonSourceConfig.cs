using System.ComponentModel.DataAnnotations;
using Telecom.Data.Entity.Inventory;
using Telecom.Data.Entity.Listing;

namespace Telecom.Data.Entity.Source;

public sealed class ComparisonSourceConfig
{
    public int Id { get; set; }
    public int SourceProviderId { get; set; }
    public SourceProvider SourceProvider { get; set; } = null!;

    public bool IsEnabled { get; set; } = true;

    public string? ComparisonInstructions { get; set; }
    public string? ConfigurationJson { get; set; }

    public ICollection<MarketComparable> MarketComparables { get; set; } = new List<MarketComparable>();
    public ICollection<ListingValuationEvidence> ListingValuationEvidence { get; set; } = new List<ListingValuationEvidence>();
    public ICollection<InventoryPriceUpdateEvidence> InventoryPriceUpdateEvidence { get; set; } = new List<InventoryPriceUpdateEvidence>();
}
