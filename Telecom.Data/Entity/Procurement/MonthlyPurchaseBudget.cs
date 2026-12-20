using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Telecom.Data.Entity.Procurement;

public sealed class MonthlyPurchaseBudget
{
    public int Id { get; set; }

    public DateTime Month { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal BudgetAmount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal ReservedAmount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal SpentAmount { get; set; }

    [MaxLength(3)]
    public string CurrencyCode { get; set; } = "USD";

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public byte[] RowVersion { get; set; } = [];

    [NotMapped]
    public decimal AvailableAmount => BudgetAmount - ReservedAmount - SpentAmount;

    public ICollection<PurchaseOrder> PurchaseOrders { get; set; } = new List<PurchaseOrder>();
}
