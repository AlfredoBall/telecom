using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Telecom.Data.Entity.Inventory;

namespace Telecom.Data.Entity.Listing;

public class ItemizedProduct
{
    public int Id { get; set; }
    public int DiscoveredListingId { get; set; }
    public DiscoveredListing DiscoveredListing { get; set; } = null!;

    // Optional link to the specific image where the AI spotted this item
    public int? ListingMediaId { get; set; }
    public ListingMedia? SourceMedia { get; set; }

    public int InventoryProductId { get; set; }
    public InventoryProduct InventoryProduct { get; set; } = null!;

    public int? ParentItemizedProductId { get; set; }
    public ItemizedProduct? ParentItemizedProduct { get; set; }
    public ICollection<ItemizedProduct> Components { get; set; } = new List<ItemizedProduct>();

    [Required, MaxLength(200)]
    public string GuessedProductName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? GuessedBrandOrModel { get; set; }

    public int Quantity { get; set; } = 1;

    // 0.0 to 1.0 score from the AI indicating certainty of identification
    public decimal IdentificationConfidence { get; set; }

    // True if the AI inferred this from an image rather than explicit listing text
    public bool InferredFromImage { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? EstimatedUnitResaleValue { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? BaselineMaxPurchasePriceSnapshot { get; set; }

    [Column(TypeName = "decimal(9,4)")]
    public decimal LotCostAdjustmentFactor { get; set; } = 1m;

    [Column(TypeName = "decimal(18,2)")]
    public decimal? EstimatedUnitCost { get; set; }

    public bool IsPricedSeparately { get; set; } = true;
    public bool? IsCompleteProduct { get; set; }

    public string? ConditionNotes { get; set; }

    public ICollection<MarketComparable> MarketComparables { get; set; } = new List<MarketComparable>();
    public ICollection<ListingValuationEvidence> ValuationEvidence { get; set; } = new List<ListingValuationEvidence>();
}