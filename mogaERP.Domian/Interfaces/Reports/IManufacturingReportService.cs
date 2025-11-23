using mogaERP.Domain.Contracts.ManufacturingModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Interfaces.Reports;

public interface IManufacturingReportService
{
    Task<ApiResponse<List<ManufacturingOrderReportResult>>> GetManufacturingOrdersReportAsync(GetManufacturingOrdersReportRequest request,CancellationToken cancellationToken = default);

    Task<ApiResponse<List<MaterialConsumptionReportResult>>> GetMaterialConsumptionReportAsync(GetMaterialConsumptionReportRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<List<OperationsReportResult>>> GetOperationsReportAsync(GetOperationsReportRequest request,CancellationToken cancellationToken = default);
}

