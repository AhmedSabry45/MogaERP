using mogaERP.Domain.Contracts.AccountingModule.DailyRestriction;
using mogaERP.Domain.Contracts.Common;

namespace mogaERP.Domain.Contracts.AccountingModule.DispensePermission;
public class DispensePermissionResponse : AuditResponse
{
    public int Id { get; set; }
    public string DispensePermissionNumber { get; set; }
    public DateTime? Date { get; set; }
    public decimal Amount { get; set; }
    public string? DispenseTo { get; set; } // يصرف الي السيد:
    public string? Notes { get; set; }
    public int? TreasuryId { get; set; }
    public string? TreasuryName { get; set; }
    public bool IsDeleted { get; set; }

    public string? CostCenterNumber { get; set; }
    public int? CostCenterId { get; set; }
    public string? AccountNumber { get; set; }
    public int? AccountId { get; set; }
    public PartialDailyRestrictionResponse DailyRestriction { get; set; } = new();
}
