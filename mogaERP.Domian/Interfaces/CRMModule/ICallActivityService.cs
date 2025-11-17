using mogaERP.Domain.Contracts.CRMModule.Activities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Interfaces.CRMModule
{
    public interface ICallActivityService
    {
        Task<ApiResponse<string>> CreateAsync(CallActivityRequest request, CancellationToken cancellationToken);
        Task<ApiResponse<IReadOnlyList<CallActivityResponse>>> GetAllAsync(SearchRequest searchRequest, CancellationToken cancellationToken);
        Task<ApiResponse<CallActivityResponse>> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<ApiResponse<string>> UpdateAsync(int id, CallActivityRequest request, CancellationToken cancellationToken);
        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken);
    }
}
