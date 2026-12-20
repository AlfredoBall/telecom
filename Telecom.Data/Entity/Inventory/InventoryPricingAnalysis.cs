using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Telecom.Data.Entity.Source;

namespace Telecom.Data.Entity.Inventory;

public enum InventoryPricingAnalysisStatus
{
    Running,
    ReadyForReview,
    Completed,
    Failed
}

public enum InventoryPriceUpdateStatus
{
    PendingApproval,
    Approved,
    Rejected,
    Applied
}

public sealed class InventoryPricingAnalysis
{
    public int Id { get; set; }
    public InventoryPricingAnalysisStatus Status { get; set; } = InventoryPricingAnalysisStatus.Running;

    [MaxLength(100)]
    public string? ModelName { get; set; }

    public string? Instructions { get; set; }
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
    public string? FailureReason { get; set; }

    public ICollection<InventoryPriceUpdateProposal> Proposals { get; set; } = new List<InventoryPriceUpdateProposal>();
}

public sealed class InventoryPriceUpdateProposal
{
    public int Id { get; set; }
    public int InventoryPricingAnalysisId { get; set; }
    public InventoryPricingAnalysis InventoryPricingAnalysis { get; set; } = null!;

    public int InventoryProductId { get; set; }
    public InventoryProduct InventoryProduct { get; set; } = null!;

    [MaxLength(100)]
    public string ProductNumberSnapshot { get; set; } = string.Empty;

    public string DescriptionSnapshot { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal CurrentPrice { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal ProposedPrice { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal DifferenceAmount { get; set; }

    [Column(TypeName = "decimal(9,4)")]
    public decimal? DifferencePercent { get; set; }

    [MaxLength(3)]
    public string CurrencyCode { get; set; } = "USD";

    [Required, MaxLength(2000)]
    public string Reasoning { get; set; } = string.Empty;

    public InventoryPriceUpdateStatus Status { get; set; } = InventoryPriceUpdateStatus.PendingApproval;
    public DateTime ProposedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReviewedAt { get; set; }
    public string? ReviewedBy { get; set; }
    public string? ReviewNotes { get; set; }
    public DateTime? AppliedAt { get; set; }

    public ICollection<InventoryPriceUpdateEvidence> Evidence { get; set; } = new List<InventoryPriceUpdateEvidence>();
}

public sealed class InventoryPriceUpdateEvidence
{
    public int Id { get; set; }
    public int InventoryPriceUpdateProposalId { get; set; }
    public InventoryPriceUpdateProposal Proposal { get; set; } = null!;

    public int ComparisonSourceConfigId { get; set; }
    public ComparisonSourceConfig ComparisonSourceConfig { get; set; } = null!;

    [Column(TypeName = "decimal(18,2)")]
    public decimal AveragePrice { get; set; }

    [MaxLength(3)]
    public string CurrencyCode { get; set; } = "USD";

    public int SampleCount { get; set; }
    public DateTime ObservedAt { get; set; } = DateTime.UtcNow;
    public string? Summary { get; set; }
}
