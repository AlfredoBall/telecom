using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Telecom.Data.Entity.Campaign;
using Telecom.Data.Entity.Procurement;
using Telecom.Data.Entity.Source;

namespace Telecom.Data.Entity.Listing;

public class DiscoveredListing
{
    public int Id { get; set; }
    public int SearchCampaignId { get; set; }
    public SearchCampaign SearchCampaign { get; set; } = null!;

    public int SearchSourceConfigId { get; set; }
    public SearchSourceConfig SearchSourceConfig { get; set; } = null!;

    [Required]
    public string ListingUrl { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? ExternalListingId { get; set; }

    [MaxLength(300)]
    public string RawTitle { get; set; } = string.Empty;

    public string? RawDescription { get; set; }

    [MaxLength(3)]
    public string CurrencyCode { get; set; } = "USD";

    [Column(TypeName = "decimal(18,2)")]
    public decimal? AskingPrice { get; set; }

    public DateTime? PostedAt { get; set; }
    public DateTime? EndsAt { get; set; }

    public ListingIntakeStatus Status { get; set; } = ListingIntakeStatus.Discovered;
    public DateTime StatusChangedAt { get; set; } = DateTime.UtcNow;

    // Seller & Contact Information
    [MaxLength(150)]
    public string? SellerName { get; set; }
    [MaxLength(150)]
    public string? ContactEmail { get; set; }
    [MaxLength(50)]
    public string? ContactPhone { get; set; }
    public string? DirectMessageUrl { get; set; }

    // AI Evaluation Summary
    public bool IsDeemedValuable { get; set; }
    public string? AiValuationReasoning { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? TotalEstimatedResaleValue { get; set; }

    public DateTime DiscoveredAt { get; set; } = DateTime.UtcNow;

    // Navigation properties for media and itemized guesses
    public ICollection<ListingMedia> Media { get; set; } = new List<ListingMedia>();
    public ICollection<ItemizedProduct> ItemizedProducts { get; set; } = new List<ItemizedProduct>();
    public ICollection<ListingStatusHistory> StatusHistory { get; set; } = new List<ListingStatusHistory>();
    public ICollection<ListingProcessingRun> ProcessingRuns { get; set; } = new List<ListingProcessingRun>();
    public ICollection<ListingValuation> Valuations { get; set; } = new List<ListingValuation>();
    public ICollection<MarketplaceListingDraft> ListingDrafts { get; set; } = new List<MarketplaceListingDraft>();
    public CraigslistListingDetails? CraigslistDetails { get; set; }
    public EbayListingDetails? EbayDetails { get; set; }
    public ICollection<PurchaseOrder> PurchaseOrders { get; set; } = new List<PurchaseOrder>();
}