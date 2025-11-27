using mogaERP.Domain.Interfaces.Dashboard;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace mogaERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet("total-revenues")]
        public async Task<IActionResult> GetTotalRevenues(CancellationToken cancellationToken)
        {
            var totalRevenues = await _dashboardService.GetTotalRevenuesAsync(cancellationToken);

            return Ok(new
            {
                isSuccess = true,
                message = "تم جلب إجمالي الإيرادات بنجاح",
                totalRevenues
            });
        }

        [HttpGet("total-expenses")]
        public async Task<IActionResult> GetTotalExpenses(CancellationToken cancellationToken)
        {
            var totalExpenses = await _dashboardService.GetTotalExpensesAsync(cancellationToken);

            return Ok(new
            {
                isSuccess = true,
                message = "تم جلب إجمالي المصروفات بنجاح",
                totalExpenses
            });
        }

        [HttpGet("net-profit")]
        public async Task<IActionResult> GetNetProfit(CancellationToken cancellationToken)
        {
            var netProfit = await _dashboardService.GetNetProfitAsync(cancellationToken);

            return Ok(new
            {
                isSuccess = true,
                message = "تم جلب صافي الأرباح بنجاح",
                netProfit
            });
        }

        [HttpGet("expenses-percentage")]
        public async Task<IActionResult> GetExpensesPercentage(CancellationToken cancellationToken)
        {
            var percentage = await _dashboardService.GetExpensesPercentageAsync(cancellationToken);
            return Ok(new
            {
                isSuccess = true,
                message = "تم جلب نسبة المصروفات بنجاح",
                result = percentage
            });
        }


        [HttpGet("monthly-cashflow")]
        public async Task<IActionResult> GetMonthlyCashFlow(CancellationToken cancellationToken)
        {
            var data = await _dashboardService.GetMonthlyCashFlowAsync(cancellationToken);
            return Ok(data);
        }

        [HttpGet("monthly-profit-growth")]
        public async Task<IActionResult> GetMonthlyProfitGrowth(CancellationToken cancellationToken)
        {
            var growthRates = await _dashboardService.GetMonthlyProfitGrowthAsync(cancellationToken);
            return Ok(new
            {
                isSuccess = true,
                message = "تم جلب معدل النمو الشهري للأرباح بنجاح",
                growthRates
            });
        }
        //هامش الربح 
        [HttpGet("total-profit-margin")]
        public async Task<IActionResult> GetTotalProfitMargin(CancellationToken cancellationToken)
        {
            var profitMargin = await _dashboardService.GetTotalProfitMarginAsync(cancellationToken);

            return Ok(new
            {
                isSuccess = true,
                message = "تم جلب إجمالي هامش الربح بنجاح",
                profitMargin
            });
        }

        // تفاصيل الربح 
        [HttpGet("net-profit-details")]
        public async Task<IActionResult> GetNetProfitDetails(CancellationToken cancellationToken)
        {
            var result = await _dashboardService.GetNetProfitDetailsAsync(cancellationToken);
            return Ok(new
            {
                isSuccess = true,
                message = "تم جلب تفاصيل صافي الربح بنجاح",
                result
            });
        }

        // تفاصيل الصروفات 

        [HttpGet("expense-breakdown")]
        public async Task<IActionResult> GetExpenseBreakdown(CancellationToken cancellationToken)
        {
            var result = await _dashboardService.GetExpenseBreakdownAsync(cancellationToken);
            return Ok(result);
        }

        [HttpGet("revenue-details")]
        public async Task<IActionResult> GetRevenueDetails(CancellationToken cancellationToken)
        {
            var result = await _dashboardService.GetRevenueDetailsAsync(cancellationToken);

            return Ok(new
            {
                isSuccess = true,
                message = "تم جلب تفاصيل الإيرادات بنجاح",
                result
            });
        }


        [HttpGet("receivable-payable")]
        public async Task<IActionResult> GetReceivablePayable(CancellationToken cancellationToken)
        {
            var result = await _dashboardService.GetReceivablePayableAsync(cancellationToken);
            if (result.IsSuccess)
                return Ok(result);
            return BadRequest(result);
        }

        [HttpGet("current-cash-balance")]
        public async Task<IActionResult> GetCurrentCashBalance(CancellationToken cancellationToken)
        {
            var balance = await _dashboardService.GetCurrentCashBalanceAsync(cancellationToken);
            return Ok(new
            {
                isSuccess = true,
                message = "تم جلب الرصيد النقدي الحالي بنجاح",
                result = balance
            });
        }

        [HttpGet("dashboard/balance/next-month")]
        public async Task<IActionResult> GetNextMonthBalance(CancellationToken cancellationToken)
        {
            var balance = await _dashboardService.GetExpectedNextMonthBalanceAsync(cancellationToken);
            return Ok(new { balance });
        }





        //ManufacturingOrdersCount
        [HttpGet("manufacturing-orders-count")]
        public async Task<IActionResult> GetManufacturingOrdersCount(CancellationToken cancellationToken)
        {
            var count = await _dashboardService.GetManufacturingOrdersCountAsync(cancellationToken);

            return Ok(new
            {
                isSuccess = true,
                message = "تم جلب عدد أوامر التصنيع بنجاح",
                count
            });
        }

        //CustomerCount

        [HttpGet("customers-count")]
        public async Task<IActionResult> GetCustomersCount(CancellationToken cancellationToken)
        {
            var count = await _dashboardService.GetCustomersCountAsync(cancellationToken);

            return Ok(new
            {
                isSuccess = true,
                message = "تم جلب عدد العملاء بنجاح",
                count
            });
        }

        [HttpGet("customers-growth-monthly")]
        public async Task<IActionResult> GetCustomerGrowthMonthly(CancellationToken cancellationToken)
        {
            var growth = await _dashboardService.GetMonthlyCustomersGrowthAsync(cancellationToken);

            return Ok(new
            {
                isSuccess = true,
                message = "تم جلب معدل نمو العملاء بنجاح",
                growth
            });
        }

        [HttpGet("top-customers")]
        public async Task<IActionResult> GetTopCustomers(CancellationToken cancellationToken)
        {
            var topCustomers = await _dashboardService.GetTopCustomersAsync(cancellationToken: cancellationToken);
            return Ok(new
            {
                isSuccess = true,
                message = "تم جلب أفضل العملاء بنجاح",
                result = topCustomers
            });
        }



        [HttpGet("financial-alerts")]
        public async Task<IActionResult> GetFinancialAlerts(CancellationToken cancellationToken)
        {
            var alerts = await _dashboardService.GetFinancialAlertsAsync(cancellationToken);
            return Ok(new
            {
                isSuccess = true,
                message = "تم جلب التنبيهات المالية بنجاح",
                alerts
            });
        }





    }
}
