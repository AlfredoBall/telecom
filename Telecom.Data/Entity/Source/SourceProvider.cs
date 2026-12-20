using System.ComponentModel.DataAnnotations;
using Telecom.Data.Entity.Procurement;

namespace Telecom.Data.Entity.Source;

public enum SourceProviderType
{
    Marketplace,
    Classifieds,
    Reseller,
    Other
}

public sealed class SourceProvider
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public SourceProviderType Type { get; set; }

    [MaxLength(2048)]
    public string? WebsiteUrl { get; set; }

    public bool IsEnabled { get; set; } = true;

    public ICollection<SearchSourceConfig> SearchConfigs { get; set; } = new List<SearchSourceConfig>();
    public ICollection<ComparisonSourceConfig> ComparisonConfigs { get; set; } = new List<ComparisonSourceConfig>();
    public ICollection<PurchaseSourceConfig> PurchaseConfigs { get; set; } = new List<PurchaseSourceConfig>();
    public ICollection<ListingSourceConfig> ListingConfigs { get; set; } = new List<ListingSourceConfig>();
    public ICollection<PurchaseQuestionTemplate> PurchaseQuestionTemplates { get; set; } = new List<PurchaseQuestionTemplate>();
}
