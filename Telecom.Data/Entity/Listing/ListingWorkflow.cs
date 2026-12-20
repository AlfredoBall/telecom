namespace Telecom.Data.Entity.Listing;

public enum ListingIntakeStatus
{
    Discovered,
    Qualified,
    Rejected,
    PendingProcessing,
    Processing,
    Processed,
    Failed
}

public enum ListingProcessingStage
{
    Qualification,
    Itemization,
    Valuation,
    DraftGeneration
}

public enum ListingProcessingStatus
{
    Running,
    Succeeded,
    Failed,
    Skipped
}

public enum MarketplaceListingDraftStatus
{
    Pending,
    Generated,
    Approved,
    Published,
    Rejected,
    Failed
}

public sealed class ListingStatusHistory
{
    public int Id { get; set; }
    public int DiscoveredListingId { get; set; }
    public DiscoveredListing DiscoveredListing { get; set; } = null!;

    public ListingIntakeStatus? PreviousStatus { get; set; }
    public ListingIntakeStatus Status { get; set; }
    public string? Reason { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
}

public sealed class ListingProcessingRun
{
    public int Id { get; set; }
    public int DiscoveredListingId { get; set; }
    public DiscoveredListing DiscoveredListing { get; set; } = null!;

    public ListingProcessingStage Stage { get; set; }
    public ListingProcessingStatus Status { get; set; } = ListingProcessingStatus.Running;
    public int Attempt { get; set; } = 1;
    public string? ModelName { get; set; }
    public string? InputSnapshotJson { get; set; }
    public string? OutputSnapshotJson { get; set; }
    public string? FailureReason { get; set; }
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
}
