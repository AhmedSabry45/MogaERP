using mogaERP.Domain.Contracts.SalesModule.SalesInvoices;
using mogaERP.Domain.Contracts.SalesModule.SalesReturns;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Interfaces.SalesModule
{
    public interface ISalesReturnService
    {
        Task<ApiResponse<SalesReturnResponse>> CreateAsync(SalesReturnRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<SalesReturnResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedResponse<SalesReturnResponse>>> GetAllAsync(SearchRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> UpdateAsync(int id, SalesReturnRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
