using mogaERP.Domain.Contracts.AccountingModule.DailyRestriction;
using mogaERP.Domain.Contracts.Common;
using mogaERP.Domain.Entities;

namespace mogaERP.Domain.Contracts.InventoryModule.MaterialIssues;
public class MaterialIssuePermissionResponse : AuditResponse
{
    public int Id { get; set; }
    public string PermissionNumber { get; set; }
    public string? DocumentNumber { get; set; }
    public DateTime? PermissionDate { get; set; }
    public int StoreId { get; set; }
    public string StoreName { get; set; }
    //public int? JobDepartmentId { get; set; }
    //public string? JobDepartmentName { get; set; }
    public string? Notes { get; set; }
    public List<MaterialIssueItemResponse> Items { get; set; } = new();

    public int? DisbursementRequestId { get; set; }
    public string? DisbursementRequestNumber { get; set; }
    public bool IsDeleted { get; set; }
    public PartialDailyRestrictionResponse DailyRestriction { get; set; } = new();

    // new 
    public int? TargetId { get; set; }
    public string? TargetName { get; set; }
    public string? Type { get; set; }
    public bool IsAutoIssue { get; set; }
}

public class MaterialIssueItemResponse
{
    public int ItemId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
    public List<MaterialIssueBatchResponse>? Batches { get; set; }
}

public class MaterialIssueBatchResponse
{
    public int BatchId { get; set; }
    public string? BatchNumber { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitCost { get; set; }
}
