using mogaERP.Domain.Contracts.Reports;

namespace mogaERP.Domain.Interfaces.Reports
{
    public interface IProfitsLossesReportService
    {
        Task<List<ProfitLossItemDto>> GetProfitsAsync(int year, int month, CancellationToken cancellationToken = default);
        Task<List<ProfitLossItemDto>> GetLossesAsync(int year, int month, CancellationToken cancellationToken = default);
        Task<decimal> GetCostOfGoodsSoldAsync(int year, int month, CancellationToken cancellationToken = default);
        Task<ProfitLossReportDto> GetProfitLossReportAsync(int year, int month, CancellationToken cancellationToken = default);
    }
}
