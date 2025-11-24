using mogaERP.Domain.Contracts.ManufacturingModule;
using mogaERP.Domain.Contracts.Reports;
using mogaERP.Domain.Interfaces.Reports;
using mogaERP.Services.Services.Reports;

namespace mogaERP.API.Controllers;
public class ReportsController(
   IItemReportService itemReportService,
   IStoreReportService storeReportService,
   IAccountReportService accountReportService,
   IKpiService kpiService,
   IProfitsLossesReportService profitsLossesReportService,
   IEmpSalariesReportService empSalariesReportService,
   IEmpInsuranceTaxReportService empInsuranceTaxReportService,
   IEmployeeRatingReportService employeeRatingReportService,
   ISupplierReportService supplierReportService,
   ICashFlowReportService cashFlowReportService,
   IEmpTurnoverReportService empTurnoverReportService,
   IVacationReportService vacationReportService,
   IPunishmentReportService punishmentReportService,
   IAttendanceReportService attendanceReportService,
   IManufacturingReportService manufacturingReportService

    ) : BaseApiController
{
    private readonly IItemReportService _itemReportService = itemReportService;
    private readonly IStoreReportService _storeReportService = storeReportService;
    private readonly IAccountReportService _accountReportService = accountReportService;
    private readonly IProfitsLossesReportService _profitsLossesReportService = profitsLossesReportService;
    private readonly IEmpSalariesReportService _empSalariesReportService = empSalariesReportService;
    private readonly IEmpInsuranceTaxReportService _empInsuranceTaxReportService = empInsuranceTaxReportService;
    private readonly IEmployeeRatingReportService _employeeRatingReportService = employeeRatingReportService;
    private readonly IKpiService _kpiService = kpiService;
    private readonly ISupplierReportService _supplierReportService = supplierReportService;
    private readonly ICashFlowReportService _cashFlowReportService = cashFlowReportService;
    private readonly IEmpTurnoverReportService _empTurnoverReportService = empTurnoverReportService;
    private readonly IVacationReportService _vacationReportService = vacationReportService;
    private readonly IPunishmentReportService _punishmentReportService = punishmentReportService;
    private readonly IAttendanceReportService _attendanceReportService = attendanceReportService;
    private readonly IManufacturingReportService _manufacturingReportService = manufacturingReportService;

    [HttpGet("accounts/{accountId}/ledger")]
    public async Task<IActionResult> GetAccountReport(int accountId, [FromQuery] DateTime fromDate, [FromQuery] DateTime toDate, CancellationToken cancellationToken)
    {
        var result = await _accountReportService.GetAccountReportAsync(accountId, fromDate, toDate, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("accounts/trial-balance")]
    public async Task<IActionResult> GetTrialBalance([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate, CancellationToken cancellationToken)
    {
        var result = await _accountReportService.GetTrialBalanceAsync(fromDate, toDate, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("accounts/balance-sheet")]
    public async Task<IActionResult> GetBalanceSheet([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate, CancellationToken cancellationToken)
    {
        var result = await _accountReportService.GetBalanceSheetAsync(fromDate, toDate, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("accounts/income-statement")]
    public async Task<IActionResult> GetIncomeStatement([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate, CancellationToken cancellationToken)
    {
        var result = await _accountReportService.GetIncomeStatementAsync(fromDate, toDate, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("accounts/financial-analysis")]
    public async Task<IActionResult> GetFinancialAnalysis([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate, CancellationToken cancellationToken)
    {
        var result = await _accountReportService.GetFinancialAnalysisAsync(fromDate, toDate, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("accounts/cash-flow")]
    public async Task<IActionResult> GetCashFlow([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate, CancellationToken cancellationToken)
    {
        var result = await _accountReportService.GetCashFlowReportAsync(fromDate, toDate, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("overdue-customers")]
    public async Task<IActionResult> GetOverdueCustomers([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate, CancellationToken cancellationToken)
    {
        var result = await _cashFlowReportService.GetOverdueCustomersAsync(fromDate, toDate, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("debt-aging")]
    public async Task<ApiResponse<GetDebtAgingResponse>> GetDebtAgingReport(
    [FromQuery] DateTime fromDate,
    [FromQuery] DateTime toDate,
    [FromQuery] int? customerId = null,
    CancellationToken cancellationToken = default)
    {
        return await _cashFlowReportService.GetDebtAgingReportAsync(fromDate, toDate, customerId, cancellationToken);
    }

    [HttpGet("accounts/company-performance")]
    public async Task<IActionResult> GetCompanyPerformance([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate, CancellationToken cancellationToken)
    {
        var result = await _accountReportService.GetCompanyPerformanceAsync(fromDate, toDate, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("items/{itemId}/movements")]
    public async Task<IActionResult> GetItemMovement(int itemId, [FromQuery] GetItemMovementRequest request, CancellationToken cancellationToken)
    {
        var result = await _itemReportService.GetItemMovementAsync(itemId, request, cancellationToken);
        return Ok(result);
    }

    [HttpGet("issue-items")]
    public async Task<IActionResult> GetStoreIssuedReportAsync([FromQuery] GetStoreIssuedReportRequest request, CancellationToken cancellationToken)
    {
        var result = await _itemReportService.GetStoreIssuedReportAsync(request, cancellationToken);
        return Ok(result);
    }
    [HttpGet("inactive-items")]
    public async Task<IActionResult> GetInactiveItemsReportAsync(CancellationToken cancellationToken)
    {
        var result = await _itemReportService.GetInactiveItemsReportAsync(cancellationToken);
        return Ok(result);
    }

    [HttpGet("items/most-selling")]
    public async Task<IActionResult> GetMostSellingItem(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken)
    {
        var result = await _itemReportService.GetMostSellingItemAsync(fromDate, toDate, cancellationToken);
        return Ok(result);
    }

    [HttpGet("stores/{storeId}/movements")]
    public async Task<IActionResult> GetStoreMovements(int storeId, [FromQuery] GetStoresMovementsRequest request, CancellationToken cancellationToken)
    {
        var result = await _storeReportService.GetStoreMovementsAsync(storeId, request, cancellationToken);
        return Ok(result);
    }

    [HttpGet("stores/{storeId}/items/order-limit")]
    public async Task<IActionResult> GetItemsOrderLimit(int storeId, CancellationToken cancellationToken)
    {
        var result = await _storeReportService.GetItemsOrderLimitAsync(storeId, cancellationToken);
        return Ok(result);
    }

    [HttpGet("stores/{storeId}/rate")]
    public async Task<IActionResult> GetStoreRate(int storeId, [FromQuery] DateTime fromDate, [FromQuery] DateTime toDate, CancellationToken cancellationToken)
    {
        var result = await _storeReportService.GetStoreRateAsync(storeId, fromDate, toDate, cancellationToken);
        return Ok(result);
    }

    //[HttpGet("reports/profits")]
    //public async Task<IActionResult> GetProfits([FromQuery] int year, [FromQuery] int month, CancellationToken cancellationToken)
    //{
    //    var data = await _profitsLossesReportService.GetProfitsAsync(year, month, cancellationToken);
    //    return Ok(data);
    //}

    //[HttpGet("reports/losses")]
    //public async Task<IActionResult> GetLosses([FromQuery] int year, [FromQuery] int month, CancellationToken cancellationToken)
    //{
    //    var data = await _profitsLossesReportService.GetLossesAsync(year, month, cancellationToken);
    //    return Ok(data);
    //}
    [HttpGet("profit-losses")]
    public async Task<IActionResult> GetProfitLossReport([FromQuery] int year, [FromQuery] int month, CancellationToken cancellationToken)
    {
        var data = await _profitsLossesReportService.GetProfitLossReportAsync(year, month, cancellationToken);

        return Ok(new
        {
            isSuccess = true,
            message = "تم جلب تقرير الأرباح والخسائر بنجاح",
            result = data
        });
    }

    [HttpGet("cash-flow")]
    public async Task<IActionResult> GetCashFlowReportAsync([FromQuery] int year, CancellationToken cancellationToken)
    {
        var data = await _cashFlowReportService.GetCashFlowReportAsync(year, cancellationToken);

        return Ok(new
        {
            isSuccess = true,
            message = "تم جلب تقرير التدفقات النقدية بنجاح",
            result = data
        });
    }

    [HttpGet("reports/employee-salaries")]
    public async Task<IActionResult> GetEmployeeSalariesReport(
        [FromQuery] int month,
        [FromQuery] int year,
        CancellationToken cancellationToken)
    {
        var result = await _empSalariesReportService.GetAllEmpSalariesAsync(month, year, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("reports/employee-insurance-tax")]
    public async Task<IActionResult> GetEmployeeInsuranceTaxReport(CancellationToken cancellationToken)
    {
        var result = await _empInsuranceTaxReportService.GetAllEmpInsuranceTaxAsync(cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }



    [HttpPost("kpi")]
    public async Task<IActionResult> GetKpiReport([FromBody] GetKpiRequest request, CancellationToken cancellationToken)
    {
        var result = await _kpiService.GetKpiReportAsync(request, cancellationToken);
        return Ok(result);
    }

    [HttpPost("active-suppliers")]
    public async Task<IActionResult> GetActiveSuppliersReport([FromBody] ActiveSuppliersRequest request, CancellationToken cancellationToken)
    {
        var result = await _supplierReportService.GetActiveSuppliersReportAsync(
            request.FromDate,
            request.ToDate,
            cancellationToken
        );

        return Ok(result);
    }

    [HttpPost("supplier-performance")]
    public async Task<IActionResult> GetSupplierPerformanceReportAsync([FromBody] GetSupplierPerformanceRequest request, CancellationToken cancellationToken)
    {
        var result = await _supplierReportService.GetSupplierPerformanceReportAsync(
            request.FromDate,
            request.ToDate,
            cancellationToken
        );

        return Ok(result);
    }

    [HttpGet("reports/employee-ratings")]
    public async Task<IActionResult> GetEmployeeRatings(CancellationToken cancellationToken)
    {
        var result = await _employeeRatingReportService.GetEmployeeRatingsAsync(cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("reports/employee-turnover")]
    public async Task<IActionResult> GetEmployeeTurnoverReport(CancellationToken cancellationToken)
    {
        var result = await _empTurnoverReportService.GetEmployeeTurnoverAsync(cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("reports/employee-vacations")]
    public async Task<IActionResult> GetEmployeeVacations([FromQuery] string employeeName, CancellationToken cancellationToken)
    {
        var result = await _vacationReportService.GetEmployeeVacationsByNameAsync(employeeName, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("reports/employee-punishments")]
    public async Task<IActionResult> GetEmployeePunishments([FromQuery] string employeeName, CancellationToken cancellationToken)
    {
        var result = await _punishmentReportService.GetEmployeePunishmentsByNameAsync(employeeName, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("by-month-year")]
    public async Task<IActionResult> GetAttendanceByMonthYear(
    [FromQuery] int month,
    [FromQuery] int year,
    CancellationToken cancellationToken)
    {
        var result = await _attendanceReportService.GetAttendanceByMonthYearAsync(month, year, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("manufacturing-orders")]
    public async Task<IActionResult> GetManufacturingOrders(
        [FromQuery] GetManufacturingOrdersReportRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _manufacturingReportService
            .GetManufacturingOrdersReportAsync(request, cancellationToken);

        return Ok(result);
    }

    [HttpGet("material-consumption")]
    public async Task<IActionResult> GetMaterialConsumption(
        [FromQuery] GetMaterialConsumptionReportRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _manufacturingReportService
            .GetMaterialConsumptionReportAsync(request, cancellationToken);

        return Ok(result);
    }

    [HttpGet("manufacturing-operations")]
    public async Task<IActionResult> GetOperations(
        [FromQuery] GetOperationsReportRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _manufacturingReportService
            .GetOperationsReportAsync(request, cancellationToken);

        return Ok(result);
    }

    [HttpGet("manufacturing-order-cost")]
    public async Task<IActionResult> GetManufacturingOrdersCostReport(
    [FromQuery] GetManufacturingOrderCostReportRequest request,
    CancellationToken cancellationToken)
    {
        var result = await _manufacturingReportService
            .GetManufacturingOrdersCostReportAsync(request, cancellationToken);

        return Ok(result);
    }

    [HttpGet("material-usage-cost")]
    public async Task<IActionResult> GetMaterialUsageReport(
    [FromQuery] GetManufacturingOrderMaterialReportRequest request,
    CancellationToken cancellationToken)
    {
        var result = await _manufacturingReportService
            .GetMaterialUsageReportAsync(request, cancellationToken);

        return Ok(result);
    }

    [HttpGet("material-loss")]
    public async Task<IActionResult> GetMaterialLossReportAsync(
    [FromQuery] GetMaterialLossReportRequest request,
    CancellationToken cancellationToken)
    {
        var result = await _manufacturingReportService
            .GetMaterialLossReportAsync(request, cancellationToken);

        return Ok(result);
    }
}

