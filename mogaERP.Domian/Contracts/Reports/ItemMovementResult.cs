namespace mogaERP.Domain.Contracts.Reports;
public class ItemMovementResult
{
    public int ItemId { get; set; }
    public string? ItemName { get; set; }
    public string? ItemGroupName { get; set; }
    public string? ItemUnit { get; set; }
    public string? StoreName { get; set; }
    public decimal PreviousBalance { get; set; }
    public decimal TotalItemIssues { get; set; }
    public decimal TotalItemReceipts { get; set; }


    public List<IssueItemsResponse> ItemIssues { get; set; } = [];
    public List<ReceiptItemsResponse> ItemReceipts { get; set; } = [];
}
public class ReceiptItemsResponse
{
    public string ReceiptNumber { get; set; }
    public string? DocumentNumber { get; set; }
    public DateTime? Date { get; set; }
    public string? ReceiptType { get; set; }
    public decimal TotalReceiptsQuantity { get; set; } = 0M;
    public decimal TotalPrice { get; set; } = 0M;
    public string? SupplierName { get; set; }
    public decimal UnitPrice { get; set; }
}
public class IssueItemsResponse
{
    public string IssueId { get; set; }
    public string? DocumentNumber { get; set; }
    public DateTime? Date { get; set; }
    public string? IssueType { get; set; }
    public string? InvoiceNumber { get; set; }
    public decimal TotalIssuesQuantity { get; set; } = 0M;
    public decimal TotalPrice { get; set; } = 0M;
    public string? SupplierName { get; set; }

    public decimal UnitPrice { get; set; }
}

public class InactiveItemResponse
{
    public int ItemId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public string? GroupName { get; set; }
    public string? UnitName { get; set; }
    public decimal? CurrentBalance { get; set; }
    public DateTime? LastInvoiceDate { get; set; }
    public int SalesCountLastYear { get; set; }
}

