namespace mogaERP.Domain.Contracts.Reports;
public class CashFlowReportResponse
{
    public decimal? OperatingActivities { get; set; }   // التدفقات التشغيلية
    public decimal? InvestingActivities { get; set; }   // التدفقات الاستثمارية
    public decimal? FinancingActivities { get; set; }   // التدفقات التمويلية
    public decimal? NetCashFlow => OperatingActivities + InvestingActivities + FinancingActivities;
}
