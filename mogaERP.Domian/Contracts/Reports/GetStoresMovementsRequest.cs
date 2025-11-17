namespace mogaERP.Domain.Contracts.Reports;
public class GetStoresMovementsRequest
{
    public DateTime? fromDate { get; set; }
    public DateTime? toDate { get; set; }

    public int? MainGroupId { get; set; }
    public int? ItemGroupId { get; set; }
}
