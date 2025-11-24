using mogaERP.Domain.Contracts.Dashboard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Interfaces.Dashboard
{
    public interface IDashboardService
    {
        Task<decimal> GetTotalRevenuesAsync(CancellationToken cancellationToken = default);

        Task<decimal> GetTotalExpensesAsync(CancellationToken cancellationToken = default);

        Task<decimal> GetNetProfitAsync(CancellationToken cancellationToken = default);

        Task<MonthlyCashFlowDto> GetMonthlyCashFlowAsync(CancellationToken cancellationToken = default);

        Task<List<decimal>> GetMonthlyProfitGrowthAsync(CancellationToken cancellationToken = default);

        //هامش الربح 
        Task<decimal> GetTotalProfitMarginAsync(CancellationToken cancellationToken = default);

        //ManufacturingOrdersCount
        Task<int> GetManufacturingOrdersCountAsync(CancellationToken cancellationToken = default);

        //CustomerCount
        Task<int> GetCustomersCountAsync(CancellationToken cancellationToken = default);

        Task<List<decimal>> GetMonthlyCustomersGrowthAsync(CancellationToken cancellationToken = default);

    }
}
