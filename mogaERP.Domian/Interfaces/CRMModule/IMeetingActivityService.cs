using mogaERP.Domain.Contracts.CRMModule.Activities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Interfaces.CRMModule
{
    public interface IMeetingActivityService
    {
        Task<ApiResponse<string>> CreateAsync(MeetingActivityRequest request, CancellationToken cancellationToken);
        Task<ApiResponse<PagedResponse<MeetingActivityResponse>>> GetAllAsync(SearchRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<MeetingActivityResponse>> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<ApiResponse<string>> UpdateAsync(int id, MeetingActivityRequest request, CancellationToken cancellationToken);
        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken);
    }
}
