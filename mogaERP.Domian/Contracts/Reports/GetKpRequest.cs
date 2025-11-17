namespace mogaERP.Domain.Contracts.Reports;

public class GetKpiRequest
{
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}
