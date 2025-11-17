using mogaERP.Domain.Contracts.Reports;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace mogaERP.Domain.Interfaces.Reports;

public interface ISupplierReportService
{
    Task<ApiResponse<ActiveSuppliersReportResponse>> GetActiveSuppliersReportAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);
    Task<ApiResponse<GetSupplierPerformanceResponse>> GetSupplierPerformanceReportAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);
}
