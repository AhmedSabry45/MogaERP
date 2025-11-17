using mogaERP.Domain.Contracts.AccountingModule.DailyRestriction;
using mogaERP.Domain.Contracts.AccountingModule.DispensePermission;

namespace mogaERP.Domain.Interfaces.AccountingModule;
public interface IDispensePermissionService
{
    Task<ApiResponse<PartialDailyRestrictionResponse>> CreateAsync(DispensePermissionRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<PagedResponse<DispensePermissionResponse>>> GetAllAsync(SearchRequest searchRequest, CancellationToken cancellationToken = default);
    Task<ApiResponse<DispensePermissionResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ApiResponse<string>> UpdateAsync(int id, DispensePermissionRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken = default);
}