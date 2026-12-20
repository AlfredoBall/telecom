using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Telecom.Data.Entity.Inventory;
using Telecom.Data.Entity.Source;

namespace Telecom.Data.Entity.Listing;

public sealed class MarketplaceListingDraft
{
    public int Id { get; set; }
    public int? DiscoveredListingId { get; set; }
    public DiscoveredListing? DiscoveredListing { get; set; }

    public int InventoryProductId { get; set; }
    public InventoryProduct InventoryProduct { get; set; } = null!;

    public int ListingSourceConfigId { get; set; }
    public ListingSourceConfig ListingSourceConfig { get; set; } = null!;

    [Required, MaxLength(50)]
    public string Marketplace { get; set; } = "eBay";

    public MarketplaceListingDraftStatus Status { get; set; } = MarketplaceListingDraftStatus.Pending;

    public int Quantity { get; set; } = 1;

    [MaxLength(80)]
    public string? Title { get; set; }

    public string? Description { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? AskingPrice { get; set; }

    [MaxLength(3)]
    public string CurrencyCode { get; set; } = "USD";

    [MaxLength(2048)]
    public string? PublishedUrl { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<MarketplaceListingDraftLine> Lines { get; set; } = new List<MarketplaceListingDraftLine>();
}

public sealed class MarketplaceListingDraftLine
{
    public int Id { get; set; }
    public int MarketplaceListingDraftId { get; set; }
    public MarketplaceListingDraft MarketplaceListingDraft { get; set; } = null!;

    public int InventoryStockItemId { get; set; }
    public InventoryStockItem InventoryStockItem { get; set; } = null!;

    public int InventoryProductId { get; set; }
    public InventoryProduct InventoryProduct { get; set; } = null!;

    public int QuantityPerListing { get; set; }
}
