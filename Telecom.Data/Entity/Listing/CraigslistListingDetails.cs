using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Telecom.Data.Entity.Listing;

public sealed class CraigslistListingDetails
{
    [Key, ForeignKey(nameof(DiscoveredListing))]
    public int DiscoveredListingId { get; set; }
    public DiscoveredListing DiscoveredListing { get; set; } = null!;

    [MaxLength(200)]
    public string? ExternalListingId { get; set; }

    [MaxLength(250)]
    public string? Location { get; set; }

    public bool? IsNegotiable { get; set; }
}
