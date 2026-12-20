using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Telecom.Data.Entity.Listing;
using Telecom.Data.Entity.Procurement;
using Telecom.Data.Entity.Shipping;

namespace Telecom.Data.Entity.Inventory;

public sealed class InventoryProduct
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string ProductNumber { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal BaselineMaxPurchasePrice { get; set; }

    [Column(TypeName = "decimal(9,4)")]
    public decimal? LearnedProfitMargin { get; set; }

    [Column(TypeName = "decimal(10,3)")]
    public decimal? UnitWeight { get; set; }

    public ShippingWeightUnit? WeightUnit { get; set; }
    public bool IsIndividuallyListable { get; set; } = true;

    [MaxLength(3)]
    public string CurrencyCode { get; set; } = "USD";

    public bool IsActive { get; set; } = true;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<ProductComponent> Components { get; set; } = new List<ProductComponent>();
    public ICollection<ProductComponent> PartOfProducts { get; set; } = new List<ProductComponent>();
    public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
    public ICollection<ProductImageGenerationRun> ImageGenerationRuns { get; set; } = new List<ProductImageGenerationRun>();
    public ICollection<ItemizedProduct> MatchedListings { get; set; } = new List<ItemizedProduct>();
    public ICollection<ListingValuationEvidence> ValuationEvidence { get; set; } = new List<ListingValuationEvidence>();
    public ICollection<InventoryPriceUpdateProposal> PriceUpdateProposals { get; set; } = new List<InventoryPriceUpdateProposal>();
    public ICollection<InventoryStockItem> StockItems { get; set; } = new List<InventoryStockItem>();
    public ICollection<PurchaseOrderLine> PurchaseOrderLines { get; set; } = new List<PurchaseOrderLine>();
    public ICollection<PurchaseIntakeLine> PurchaseIntakeLines { get; set; } = new List<PurchaseIntakeLine>();
    public ICollection<MarketplaceListingDraft> ListingDrafts { get; set; } = new List<MarketplaceListingDraft>();
}

public sealed class ProductComponent
{
    public int ProductId { get; set; }
    public InventoryProduct Product { get; set; } = null!;

    public int ComponentProductId { get; set; }
    public InventoryProduct ComponentProduct { get; set; } = null!;

    public int QuantityPerProduct { get; set; }
}
