using Telecom.Data.Entity.Procurement;

namespace Telecom.Data.Entity.Source;

public sealed class PurchaseSourceConfig
{
    public int Id { get; set; }
    public int SourceProviderId { get; set; }
    public SourceProvider SourceProvider { get; set; } = null!;

    public bool IsEnabled { get; set; } = true;
    public string? PurchaseInstructions { get; set; }
    public string? ConfigurationJson { get; set; }

    public ICollection<PurchaseOrder> PurchaseOrders { get; set; } = new List<PurchaseOrder>();
}
