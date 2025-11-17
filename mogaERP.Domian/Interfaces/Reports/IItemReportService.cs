using mogaERP.Domain.Contracts.Reports;

namespace mogaERP.Domain.Interfaces.Reports;
public interface IItemReportService
{
    Task<ApiResponse<ItemMovementResult>> GetItemMovementAsync(int id, GetItemMovementRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<List<MostSellingItems>>> GetMostSellingItemAsync(DateTime fromDate , DateTime toDate , CancellationToken cancellationToken = default);
    Task<ApiResponse<StoreIssuedReportResult>> GetStoreIssuedReportAsync(GetStoreIssuedReportRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<List<InactiveItemResponse>>> GetInactiveItemsReportAsync(CancellationToken cancellationToken = default);
}
