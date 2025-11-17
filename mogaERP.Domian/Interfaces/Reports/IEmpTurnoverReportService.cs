using mogaERP.Domain.Contracts.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Interfaces.Reports
{
    public interface IEmpTurnoverReportService
    {
        Task<ApiResponse<EmpTurnoverReportDto>> GetEmployeeTurnoverAsync(CancellationToken cancellationToken = default);
    }
}
