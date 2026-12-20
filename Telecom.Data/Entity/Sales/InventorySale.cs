using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Telecom.Data.Entity.Accounting;
using Telecom.Data.Entity.Listing;
using Telecom.Data.Entity.Source;
using Telecom.Data.Entity.Inventory;

namespace Telecom.Data.Entity.Sales;

public enum InventorySaleStatus
{
    Listed,
    Sold,
    Cancelled
}

public sealed class InventorySale
{
    public int Id { get; set; }

    public int ListingSourceConfigId { get; set; }
    public ListingSourceConfig ListingSourceConfig { get; set; } = null!;

    public int? MarketplaceListingDraftId { get; set; }
    public MarketplaceListingDraft? MarketplaceListingDraft { get; set; }

    [MaxLength(200)]
    public string? ExternalSaleId { get; set; }

    public InventorySaleStatus Status { get; set; } = InventorySaleStatus.Listed;

    [Column(TypeName = "decimal(18,2)")]
    public decimal? GrossAmount { get; set; }

    [MaxLength(3)]
    public string CurrencyCode { get; set; } = "USD";

    public DateTime? SoldAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<InventorySaleLine> Lines { get; set; } = new List<InventorySaleLine>();
    public ICollection<Receivable> Receivables { get; set; } = new List<Receivable>();
}

public sealed class InventorySaleLine
{
    public int Id { get; set; }
    public int InventorySaleId { get; set; }
    public InventorySale InventorySale { get; set; } = null!;

    public int InventoryStockItemId { get; set; }
    public InventoryStockItem InventoryStockItem { get; set; } = null!;

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitSalePrice { get; set; }

    public ICollection<InventoryMovement> Movements { get; set; } = new List<InventoryMovement>();
}
