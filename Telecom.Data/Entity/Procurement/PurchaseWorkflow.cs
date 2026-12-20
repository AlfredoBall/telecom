using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Telecom.Data.Entity.Inventory;
using Telecom.Data.Entity.Listing;
using Telecom.Data.Entity.Shipping;
using Telecom.Data.Entity.Source;

namespace Telecom.Data.Entity.Procurement;

public enum PurchaseOrderStatus
{
    Draft,
    ContactingSeller,
    Negotiating,
    AwaitingApproval,
    Approved,
    Finalized,
    AwaitingPayment,
    Paid,
    AwaitingShipment,
    InTransit,
    Receiving,
    Received,
    Cancelled,
    Rejected
}

public enum PurchaseOfferStatus
{
    Draft,
    PendingApproval,
    Approved,
    Submitted,
    AwaitingSeller,
    Countered,
    Accepted,
    Rejected,
    Withdrawn,
    Expired
}

public enum PurchaseOfferRevisionAction
{
    AiSuggested,
    UserOverride,
    SellerCountered,
    Approved,
    Rejected,
    Submitted,
    Accepted,
    Withdrawn,
    Expired
}

public enum PurchaseOfferActor
{
    Ai,
    User,
    Seller,
    System
}

public enum PurchaseWorkflowStepType
{
    InitialContact,
    QualityAssessment,
    SellerFollowUp,
    PriceNegotiation,
    PurchaseApproval,
    Finalization,
    Payment,
    Shipping,
    Receiving
}

public enum PurchaseWorkflowStepStatus
{
    Pending,
    InProgress,
    Completed,
    Skipped,
    Failed
}

public enum PurchaseQuestionStatus
{
    Pending,
    Asked,
    Answered,
    Skipped
}

public enum SellerInteractionChannel
{
    Email,
    MarketplaceMessaging,
    Phone,
    InPerson
}

public enum SellerInteractionDirection
{
    Outbound,
    Inbound
}

public enum PurchaseIntakeStatus
{
    AwaitingShipment,
    InTransit,
    Receiving,
    Received,
    Cancelled
}

public enum IntakeVerificationStatus
{
    AwaitingVerification,
    Confirmed,
    Discrepancy
}

public sealed class PurchaseOrder
{
    public int Id { get; set; }
    public int DiscoveredListingId { get; set; }
    public DiscoveredListing DiscoveredListing { get; set; } = null!;

    public int PurchaseSourceConfigId { get; set; }
    public PurchaseSourceConfig PurchaseSourceConfig { get; set; } = null!;

    public int MonthlyPurchaseBudgetId { get; set; }
    public MonthlyPurchaseBudget MonthlyPurchaseBudget { get; set; } = null!;

    public PurchaseOrderStatus Status { get; set; } = PurchaseOrderStatus.Draft;

    [MaxLength(3)]
    public string CurrencyCode { get; set; } = "USD";

    [Column(TypeName = "decimal(18,2)")]
    public decimal ItemSubtotal { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal EstimatedShippingCost { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal EstimatedInsuranceCost { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal EstimatedTax { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? FinalizedAt { get; set; }
    public DateTime? PaidAt { get; set; }
    public DateTime? ReceivedAt { get; set; }

    public ICollection<PurchaseOrderLine> Lines { get; set; } = new List<PurchaseOrderLine>();
    public ICollection<PurchaseOrderPayment> Payments { get; set; } = new List<PurchaseOrderPayment>();
    public ICollection<PurchaseWorkflowStep> Steps { get; set; } = new List<PurchaseWorkflowStep>();
    public ICollection<PurchaseOrderQuestion> Questions { get; set; } = new List<PurchaseOrderQuestion>();
    public ICollection<SellerInteraction> SellerInteractions { get; set; } = new List<SellerInteraction>();
    public ICollection<PurchaseOrderStatusHistory> StatusHistory { get; set; } = new List<PurchaseOrderStatusHistory>();
    public ICollection<PurchaseShipment> Shipments { get; set; } = new List<PurchaseShipment>();
    public PurchaseIntake? Intake { get; set; }
    public PurchaseOffer? Offer { get; set; }
}

public sealed class PurchaseOrderLine
{
    public int Id { get; set; }
    public int PurchaseOrderId { get; set; }
    public PurchaseOrder PurchaseOrder { get; set; } = null!;

    public int InventoryProductId { get; set; }
    public InventoryProduct InventoryProduct { get; set; } = null!;

    public int? ItemizedProductId { get; set; }
    public ItemizedProduct? ItemizedProduct { get; set; }

    [MaxLength(100)]
    public string? ProductNumberSnapshot { get; set; }

    [Required]
    public string ProductDescriptionSnapshot { get; set; } = string.Empty;

    public int ExpectedQuantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal AgreedUnitPrice { get; set; }
}

public sealed class PurchaseOrderPayment
{
    public int Id { get; set; }
    public int PurchaseOrderId { get; set; }
    public PurchaseOrder PurchaseOrder { get; set; } = null!;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [MaxLength(3)]
    public string CurrencyCode { get; set; } = "USD";

    [MaxLength(100)]
    public string? PaymentMethod { get; set; }

    [MaxLength(200)]
    public string? ExternalPaymentId { get; set; }

    public DateTime PaidAt { get; set; }
}

public sealed class PurchaseWorkflowStep
{
    public int Id { get; set; }
    public int PurchaseOrderId { get; set; }
    public PurchaseOrder PurchaseOrder { get; set; } = null!;

    public PurchaseWorkflowStepType Step { get; set; }
    public PurchaseWorkflowStepStatus Status { get; set; } = PurchaseWorkflowStepStatus.Pending;
    public int Sequence { get; set; }
    public string? Instructions { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}

public sealed class PurchaseQuestionTemplate
{
    public int Id { get; set; }
    public int SourceProviderId { get; set; }
    public SourceProvider SourceProvider { get; set; } = null!;

    [Required, MaxLength(100)]
    public string QuestionKey { get; set; } = string.Empty;

    [Required, MaxLength(1000)]
    public string QuestionText { get; set; } = string.Empty;

    public PurchaseWorkflowStepType Step { get; set; }
    public SellerInteractionChannel Channel { get; set; }
    public bool IsRequired { get; set; }
    public int Sequence { get; set; }
    public bool IsEnabled { get; set; } = true;
}

public sealed class PurchaseOrderQuestion
{
    public int Id { get; set; }
    public int PurchaseOrderId { get; set; }
    public PurchaseOrder PurchaseOrder { get; set; } = null!;

    public int? PurchaseQuestionTemplateId { get; set; }
    public PurchaseQuestionTemplate? Template { get; set; }

    [Required, MaxLength(100)]
    public string QuestionKeySnapshot { get; set; } = string.Empty;

    [Required, MaxLength(1000)]
    public string QuestionTextSnapshot { get; set; } = string.Empty;

    public PurchaseWorkflowStepType Step { get; set; }
    public SellerInteractionChannel Channel { get; set; }
    public PurchaseQuestionStatus Status { get; set; } = PurchaseQuestionStatus.Pending;

    public string? Answer { get; set; }
    public DateTime? AskedAt { get; set; }
    public DateTime? AnsweredAt { get; set; }
}

public sealed class SellerInteraction
{
    public int Id { get; set; }
    public int PurchaseOrderId { get; set; }
    public PurchaseOrder PurchaseOrder { get; set; } = null!;

    public int? PurchaseOrderQuestionId { get; set; }
    public PurchaseOrderQuestion? PurchaseOrderQuestion { get; set; }

    public SellerInteractionChannel Channel { get; set; }
    public SellerInteractionDirection Direction { get; set; }

    [MaxLength(200)]
    public string? ExternalMessageId { get; set; }

    [MaxLength(500)]
    public string? Subject { get; set; }

    [Required]
    public string Body { get; set; } = string.Empty;

    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
}

public sealed class PurchaseOrderStatusHistory
{
    public int Id { get; set; }
    public int PurchaseOrderId { get; set; }
    public PurchaseOrder PurchaseOrder { get; set; } = null!;

    public PurchaseOrderStatus? PreviousStatus { get; set; }
    public PurchaseOrderStatus Status { get; set; }
    public string? Reason { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
}

public sealed class PurchaseIntake
{
    public int Id { get; set; }
    public int PurchaseOrderId { get; set; }
    public PurchaseOrder PurchaseOrder { get; set; } = null!;

    public PurchaseIntakeStatus Status { get; set; } = PurchaseIntakeStatus.AwaitingShipment;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime PurchaseFinalizedAtSnapshot { get; set; }
    public DateTime PurchasePaidAtSnapshot { get; set; }
    public DateTime? ReceivedAt { get; set; }

    public ICollection<PurchaseIntakeLine> Lines { get; set; } = new List<PurchaseIntakeLine>();
}

public sealed class PurchaseIntakeLine
{
    public int Id { get; set; }
    public int PurchaseIntakeId { get; set; }
    public PurchaseIntake PurchaseIntake { get; set; } = null!;

    public int PurchaseOrderLineId { get; set; }
    public PurchaseOrderLine PurchaseOrderLine { get; set; } = null!;

    public int InventoryProductId { get; set; }
    public InventoryProduct InventoryProduct { get; set; } = null!;

    public int? ReceivedInventoryProductId { get; set; }
    public InventoryProduct? ReceivedInventoryProduct { get; set; }

    [Required]
    public string ExpectedDescriptionSnapshot { get; set; } = string.Empty;

    public int ExpectedQuantity { get; set; }

    [MaxLength(100)]
    public string? ReceivedProductNumber { get; set; }

    public string? ReceivedDescription { get; set; }
    public int? ReceivedQuantity { get; set; }
    public IntakeVerificationStatus VerificationStatus { get; set; } = IntakeVerificationStatus.AwaitingVerification;
    public DateTime? VerifiedAt { get; set; }

    public int? InventoryStockItemId { get; set; }
    public InventoryStockItem? InventoryStockItem { get; set; }
}

public sealed class PurchaseOffer
{
    public int Id { get; set; }
    public int PurchaseOrderId { get; set; }
    public PurchaseOrder PurchaseOrder { get; set; } = null!;

    public PurchaseOfferStatus Status { get; set; } = PurchaseOfferStatus.Draft;
    public int CurrentRevisionNumber { get; set; }

    [MaxLength(200)]
    public string? ExternalOfferId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<PurchaseOfferRevision> Revisions { get; set; } = new List<PurchaseOfferRevision>();
}

public sealed class PurchaseOfferRevision
{
    public int Id { get; set; }
    public int PurchaseOfferId { get; set; }
    public PurchaseOffer PurchaseOffer { get; set; } = null!;

    public int RevisionNumber { get; set; }
    public PurchaseOfferRevisionAction Action { get; set; }
    public PurchaseOfferActor Actor { get; set; }

    public int? BasedOnRevisionId { get; set; }
    public PurchaseOfferRevision? BasedOnRevision { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? AiSuggestedAmount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal OfferAmount { get; set; }

    [MaxLength(3)]
    public string CurrencyCode { get; set; } = "USD";

    [MaxLength(2000)]
    public string? Reasoning { get; set; }

    [MaxLength(1000)]
    public string? OverrideReason { get; set; }

    [MaxLength(200)]
    public string? DecisionBy { get; set; }

    public DateTime? DecidedAt { get; set; }

    [MaxLength(200)]
    public string? ExternalOfferId { get; set; }

    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;
}
