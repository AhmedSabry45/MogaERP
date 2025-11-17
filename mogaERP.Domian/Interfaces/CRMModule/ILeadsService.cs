using mogaERP.Domain.Contracts.CRMModule.Leads;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Interfaces.CRMModule
{
    public interface ILeadService
    {
        Task<ApiResponse<string>> CreateAsync(LeadRequest request, CancellationToken cancellationToken);
        Task<ApiResponse<IReadOnlyList<LeadResponse>>> GetAllAsync(SearchRequest searchRequest, CancellationToken cancellationToken);
        Task<ApiResponse<LeadResponse>> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<ApiResponse<string>> UpdateStatusAsync(int id, LeadStatus newStatus, CancellationToken cancellationToken);
        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken);
        Task<ApiResponse<string>> ImportFromExcelAsync(Stream excelFile, CancellationToken cancellationToken);
    }
}
