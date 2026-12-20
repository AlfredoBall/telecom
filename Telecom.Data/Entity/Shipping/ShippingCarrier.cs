using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Telecom.Data.Entity.Procurement;

namespace Telecom.Data.Entity.Shipping;

public enum ShippingWeightUnit
{
    Ounce,
    Pound,
    Gram,
    Kilogram
}

public enum PurchaseShipmentStatus
{
    RateReceived,
    LabelCreated,
    Shipped,
    Delivered,
    Failed,
    Cancelled
}

public sealed class ShippingCarrier
{
    public int Id { get; set; }

    [Required, MaxLength(20)]
    public string Code { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public bool IsEnabled { get; set; } = true;

    public ICollection<PurchaseShipment> PurchaseShipments { get; set; } = new List<PurchaseShipment>();
}

public sealed class PurchaseShipment
{
    public int Id { get; set; }
    public int PurchaseOrderId { get; set; }
    public PurchaseOrder PurchaseOrder { get; set; } = null!;

    public int ShippingCarrierId { get; set; }
    public ShippingCarrier ShippingCarrier { get; set; } = null!;

    [MaxLength(100)]
    public string? ServiceCode { get; set; }

    [MaxLength(200)]
    public string? ProviderShipmentId { get; set; }

    [MaxLength(200)]
    public string? ProviderLabelId { get; set; }

    [MaxLength(200)]
    public string? TrackingNumber { get; set; }

    [Column(TypeName = "decimal(9,3)")]
    public decimal Weight { get; set; }

    public ShippingWeightUnit WeightUnit { get; set; } = ShippingWeightUnit.Pound;

    [Column(TypeName = "decimal(9,2)")]
    public decimal? Length { get; set; }

    [Column(TypeName = "decimal(9,2)")]
    public decimal? Width { get; set; }

    [Column(TypeName = "decimal(9,2)")]
    public decimal? Height { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? QuotedCost { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? ActualCost { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? InsuranceCost { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? InsuredValue { get; set; }

    [MaxLength(3)]
    public string CurrencyCode { get; set; } = "USD";

    public PurchaseShipmentStatus Status { get; set; } = PurchaseShipmentStatus.RateReceived;
    public DateTime? LabelCreatedAt { get; set; }
    public DateTime? ShippedAt { get; set; }
    public DateTime? DeliveredAt { get; set; }
    public DateTime? LastTrackingUpdateAt { get; set; }
}
