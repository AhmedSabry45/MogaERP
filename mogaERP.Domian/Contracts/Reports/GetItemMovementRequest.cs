namespace mogaERP.Domain.Contracts.Reports;
public class GetItemMovementRequest
{
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public int StoreId { get; set; }
}
