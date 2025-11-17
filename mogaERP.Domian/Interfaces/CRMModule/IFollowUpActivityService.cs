using mogaERP.Domain.Contracts.CRMModule.Activities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Interfaces.CRMModule
{
    public interface IFollowUpActivityService
    {
        Task<ApiResponse<string>> CreateAsync(FollowUpActivityRequest request, CancellationToken cancellationToken);
        Task<ApiResponse<IReadOnlyList<FollowUpActivityResponse>>> GetAllAsync(SearchRequest searchRequest, CancellationToken cancellationToken);
        Task<ApiResponse<FollowUpActivityResponse>> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<ApiResponse<string>> UpdateAsync(int id, FollowUpActivityRequest request, CancellationToken cancellationToken);
        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken);
    }
}
