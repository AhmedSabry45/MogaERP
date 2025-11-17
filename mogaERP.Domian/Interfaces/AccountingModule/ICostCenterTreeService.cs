using mogaERP.Domain.Contracts.AccountingModule.AccountTree;
using mogaERP.Domain.Contracts.AccountingModule.CostCenterTree;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace mogaERP.Domain.Interfaces.AccountingModule
{
    public interface ICostCenterTreeService
    {
        Task<ApiResponse<List<CostCenterTreeResponse>>> GetAllAsync(SearchRequest request , CancellationToken cancellationToken = default);
        Task<ApiResponse<CostCenterTreeResponse>> GetByIdAsync( int costCenterId, CancellationToken cancellationToken = default);
        Task<ApiResponse<List<CostCenterTreeResponse>>> GetHierarchicalAsync(string? searchText = null, CancellationToken cancellationToken = default);
        Task<ApiResponse<CostCenterTreeResponse>> CreateAsync(CostCenterTreeRequest request,CancellationToken cancellationToken = default);
        Task<ApiResponse<CostCenterTreeResponse>> UpdateAsync(int costCenterId, CostCenterTreeRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> DeleteAsync( int costCenterId, CancellationToken cancellationToken = default);
        // Helpers
        Task<ApiResponse<string>> GenerateCostCenterNumberAsync(int? parentCostCenterId, CancellationToken cancellationToken = default);
    }
}
