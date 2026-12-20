using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Telecom.Data.Entity.Listing;

public sealed class EbayListingDetails
{
    [Key, ForeignKey(nameof(DiscoveredListing))]
    public int DiscoveredListingId { get; set; }
    public DiscoveredListing DiscoveredListing { get; set; } = null!;

    [MaxLength(50)]
    public string? EbayItemId { get; set; }

    [MaxLength(100)]
    public string? Condition { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? ShippingPrice { get; set; }

    [Column(TypeName = "decimal(5,2)")]
    public decimal? SellerFeedbackScore { get; set; }

    public bool? IsAuction { get; set; }
}
