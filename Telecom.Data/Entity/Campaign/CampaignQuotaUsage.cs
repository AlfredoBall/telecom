namespace Telecom.Data.Entity.Campaign;

public sealed class CampaignQuotaUsage
{
    public int Id { get; set; }
    public int CampaignQuotaId { get; set; }
    public CampaignQuota CampaignQuota { get; set; } = null!;

    public DateTime WindowStartsAt { get; set; }
    public int UnitsConsumed { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public byte[] RowVersion { get; set; } = [];
}
