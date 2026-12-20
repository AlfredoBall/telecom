using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Telecom.Data.Entity.Listing;

public sealed class ListingValuation
{
    public int Id { get; set; }
    public int DiscoveredListingId { get; set; }
    public DiscoveredListing DiscoveredListing { get; set; } = null!;

    [Column(TypeName = "decimal(18,2)")]
    public decimal EstimatedResaleValue { get; set; }

    [Column(TypeName = "decimal(5,4)")]
    public decimal Confidence { get; set; }

    [MaxLength(3)]
    public string CurrencyCode { get; set; } = "USD";

    public string Reasoning { get; set; } = string.Empty;
    public DateTime EstimatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<ListingValuationEvidence> Evidence { get; set; } = new List<ListingValuationEvidence>();
}
