using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Telecom.Data.Entity.Inventory;

public enum ProductImageKind
{
    Sourced,
    Generated
}

public enum ProductImageApprovalStatus
{
    NotRequired,
    PendingApproval,
    Approved,
    Rejected
}

public enum ProductImageGenerationStatus
{
    Pending,
    Running,
    AwaitingApproval,
    Completed,
    Failed
}

public sealed class ProductImage
{
    public int Id { get; set; }
    public int InventoryProductId { get; set; }
    public InventoryProduct InventoryProduct { get; set; } = null!;

    public int? ProductImageGenerationRunId { get; set; }
    public ProductImageGenerationRun? GenerationRun { get; set; }

    public ProductImageKind Kind { get; set; }
    public ProductImageApprovalStatus ApprovalStatus { get; set; } = ProductImageApprovalStatus.NotRequired;

    [Required, MaxLength(2048)]
    public string ImageUrl { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? ModelName { get; set; }

    public string? Prompt { get; set; }

    [MaxLength(2000)]
    public string? ReviewNotes { get; set; }

    [MaxLength(200)]
    public string? ReviewedBy { get; set; }

    public DateTime? ReviewedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<ProductImageReference> SourceReferences { get; set; } = new List<ProductImageReference>();
    public ICollection<ProductImageReference> ReferencedBy { get; set; } = new List<ProductImageReference>();
}

public sealed class ProductImageGenerationRun
{
    public int Id { get; set; }
    public int InventoryProductId { get; set; }
    public InventoryProduct InventoryProduct { get; set; } = null!;

    public ProductImageGenerationStatus Status { get; set; } = ProductImageGenerationStatus.Pending;

    [Range(1, 3)]
    public int RequestedImageCount { get; set; } = 3;

    [MaxLength(200)]
    public string? ModelName { get; set; }

    public string? InventorySnapshot { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }

    [MaxLength(2000)]
    public string? FailureReason { get; set; }

    public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
}

public sealed class ProductImageReference
{
    public int GeneratedImageId { get; set; }
    public ProductImage GeneratedImage { get; set; } = null!;

    public int SourceImageId { get; set; }
    public ProductImage SourceImage { get; set; } = null!;

    [MaxLength(1000)]
    public string? RelevanceNotes { get; set; }
}
