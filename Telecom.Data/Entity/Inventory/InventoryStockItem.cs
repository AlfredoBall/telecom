using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Telecom.Data.Entity.Procurement;
using Telecom.Data.Entity.Sales;

namespace Telecom.Data.Entity.Inventory;

public enum InventoryMovementType
{
    PurchaseReceived,
    SaleCompleted
}

public sealed class InventoryStockItem
{
    public int Id { get; set; }

    public int InventoryProductId { get; set; }
    public InventoryProduct InventoryProduct { get; set; } = null!;

    [MaxLength(100)]
    public string? ProductNumberSnapshot { get; set; }

    [Required]
    public string DescriptionSnapshot { get; set; } = string.Empty;

    public int QuantityOnHand { get; set; }
    public int QuantityReservedForListings { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPurchasePrice { get; set; }

    [MaxLength(3)]
    public string CurrencyCode { get; set; } = "USD";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<InventoryMovement> Movements { get; set; } = new List<InventoryMovement>();
}

public sealed class InventoryMovement
{
    public int Id { get; set; }
    public int InventoryStockItemId { get; set; }
    public InventoryStockItem InventoryStockItem { get; set; } = null!;

    public InventoryMovementType Type { get; set; }
    public int QuantityChange { get; set; }

    public int? PurchaseIntakeLineId { get; set; }
    public PurchaseIntakeLine? PurchaseIntakeLine { get; set; }

    public int? InventorySaleLineId { get; set; }
    public InventorySaleLine? InventorySaleLine { get; set; }

    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
}
