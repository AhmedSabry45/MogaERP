using mogaERP.Domain.Contracts.AccountingModule.DailyRestriction;
using mogaERP.Domain.Contracts.Common;

namespace mogaERP.Domain.Contracts.AccountingModule.SupplyReceipt;
public class SupplyReceiptResponse : AuditResponse
{
    public int Id { get; set; }
    public string SupplyReceiptNumber { get; set; }
    public int TreasuryId { get; set; }
    public string? TreasuryName { get; set; }
    public DateTime? Date { get; set; }
    public string? ReceivedFrom { get; set; }
    public string? AccountNumber { get; set; }
    public int? AccountId { get; set; }
    public decimal Amount { get; set; }
    public string? Description { get; set; }
    public int? CostCenterId { get; set; }
    public string? CostCenterName { get; set; }
    public bool IsDeleted { get; set; }
    public PartialDailyRestrictionResponse DailyRestriction { get; set; } = new();

    public bool HasInvoice { get; set; }
    public int? InvoiceId { get; set; }
    public string? InvoiceNumber { get; set; }
}