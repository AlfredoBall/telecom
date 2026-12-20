using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Telecom.Data.Entity.Sales;
using Telecom.Data.Entity.Source;

namespace Telecom.Data.Entity.Accounting;

public enum ReceivableApplicationStatus
{
    PendingApproval,
    Approved,
    Rejected,
    Applied
}

public sealed class Receivable
{
    public int Id { get; set; }
    public int InventorySaleId { get; set; }
    public InventorySale InventorySale { get; set; } = null!;

    [Column(TypeName = "decimal(18,2)")]
    public decimal AmountDue { get; set; }

    [MaxLength(3)]
    public string CurrencyCode { get; set; } = "USD";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DueAt { get; set; }

    public ICollection<ReceivableApplication> Applications { get; set; } = new List<ReceivableApplication>();
}

public sealed class ReceivablePayment
{
    public int Id { get; set; }

    public int? SourceProviderId { get; set; }
    public SourceProvider? SourceProvider { get; set; }

    [MaxLength(200)]
    public string? ExternalPaymentId { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [MaxLength(3)]
    public string CurrencyCode { get; set; } = "USD";

    public DateTime ReceivedAt { get; set; }
    public ICollection<ReceivableApplication> Applications { get; set; } = new List<ReceivableApplication>();
}

public sealed class ReceivableApplication
{
    public int Id { get; set; }
    public int ReceivableId { get; set; }
    public Receivable Receivable { get; set; } = null!;

    public int ReceivablePaymentId { get; set; }
    public ReceivablePayment ReceivablePayment { get; set; } = null!;

    public int? InventorySaleLineId { get; set; }
    public InventorySaleLine? InventorySaleLine { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    public ReceivableApplicationStatus Status { get; set; } = ReceivableApplicationStatus.PendingApproval;

    [Required, MaxLength(2000)]
    public string Reasoning { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? DecisionBy { get; set; }

    public DateTime ProposedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DecidedAt { get; set; }
    public DateTime? AppliedAt { get; set; }

    [MaxLength(1000)]
    public string? DecisionNotes { get; set; }
}
