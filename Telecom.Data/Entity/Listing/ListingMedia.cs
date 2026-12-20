using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Telecom.Data.Entity.Listing;

public class ListingMedia
{
    public int Id { get; set; }
    public int DiscoveredListingId { get; set; }
    public DiscoveredListing DiscoveredListing { get; set; } = null!;

    [Required]
    public string ImageUrl { get; set; } = string.Empty;

    [MaxLength(30)]
    public string MediaType { get; set; } = "Image";

    // Store raw vision model output (e.g., bounding boxes or OCR text from labels)
    public string? VisionAnalysisSummary { get; set; }
}