using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Telecom.Data.Entity.Inventory;
using Telecom.Data.Entity.Source;

namespace Telecom.Data.Entity.Listing;

public enum ValuationEvidenceSourceType
{
    OwnedInventory,
    ExternalMarket
}

public sealed class ListingValuationEvidence
{
    public int Id { get; set; }
    public int ListingValuationId { get; set; }
    public ListingValuation ListingValuation { get; set; } = null!;

    public int? ItemizedProductId { get; set; }
    public ItemizedProduct? ItemizedProduct { get; set; }

    public ValuationEvidenceSourceType SourceType { get; set; }

    public int? InventoryProductId { get; set; }
    public InventoryProduct? InventoryProduct { get; set; }

    public int? ComparisonSourceConfigId { get; set; }
    public ComparisonSourceConfig? ComparisonSourceConfig { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [MaxLength(3)]
    public string CurrencyCode { get; set; } = "USD";

    public int SampleCount { get; set; } = 1;
    public DateTime ObservedAt { get; set; } = DateTime.UtcNow;
    public string? Context { get; set; }
}
