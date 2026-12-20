using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Telecom.Data.Entity.Source;

namespace Telecom.Data.Entity.Listing;

public sealed class MarketComparable
{
    public int Id { get; set; }
    public int ItemizedProductId { get; set; }
    public ItemizedProduct ItemizedProduct { get; set; } = null!;

    public int ComparisonSourceConfigId { get; set; }
    public ComparisonSourceConfig ComparisonSourceConfig { get; set; } = null!;

    [Required, MaxLength(50)]
    public string SourcePlatform { get; set; } = "eBay";

    [MaxLength(200)]
    public string? ExternalListingId { get; set; }

    [Required, MaxLength(2048)]
    public string ListingUrl { get; set; } = string.Empty;

    [Required, MaxLength(300)]
    public string Title { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [MaxLength(3)]
    public string CurrencyCode { get; set; } = "USD";

    [MaxLength(100)]
    public string? Condition { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime ObservedAt { get; set; } = DateTime.UtcNow;
}
