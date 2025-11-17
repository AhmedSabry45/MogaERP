using Microsoft.Extensions.Logging;
using mogaERP.Domain.Contracts.Reports;
using mogaERP.Domain.Interfaces.Common;
using mogaERP.Domain.Interfaces.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Services.Services.Reports;


public class KPIService : IKpiService
{

    private readonly IEmployeeRatingReportService _employeeRatingReportService;
    private readonly IAttendanceReportService _attendanceReportService;
    private readonly IEmpTurnoverReportService _empTurnoverReportService;
    private readonly IItemReportService _itemReportService;
    private readonly IAccountReportService _companyPerformanceService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<KPIService> _logger;

    public KPIService(
        IUnitOfWork unitOfWork,
        IEmployeeRatingReportService employeeRatingReportService,
        IAttendanceReportService attendanceReportService,
        IEmpTurnoverReportService empTurnoverReportService,
        IItemReportService itemReportService,
        IAccountReportService companyPerformanceService,

        ILogger<KPIService> logger)
    {
        _employeeRatingReportService = employeeRatingReportService;
        _attendanceReportService = attendanceReportService;
        _unitOfWork = unitOfWork;
        _empTurnoverReportService = empTurnoverReportService;
        _companyPerformanceService = companyPerformanceService;
        _itemReportService = itemReportService;
        _logger = logger;
    }
    public async Task<ApiResponse<GetKpiResponse>> GetKpiReportAsync(GetKpiRequest request, CancellationToken cancellationToken = default)
    {
        var fromDateTime = request.FromDate ?? DateTime.Now.AddMonths(-1);
        var toDateTime = request.ToDate ?? DateTime.Now;

        var fromDate = request.FromDate ?? DateTime.Now.AddMonths(-1);
        var toDate = request.ToDate ?? DateTime.Now;

        var companyPerformanceResult = await _companyPerformanceService.GetCompanyPerformanceAsync(fromDate, toDate, cancellationToken);
        var ratingResult = await _employeeRatingReportService.GetEmployeeRatingsAsync(cancellationToken);

        var turnoverResult = await _empTurnoverReportService.GetEmployeeTurnoverAsync(cancellationToken);
        var inactiveItemsResult = await _itemReportService.GetInactiveItemsReportAsync(cancellationToken);

        var month = toDate.Month;
        var year = toDate.Year;
        var attendanceResult = await _attendanceReportService.GetAttendanceByMonthYearAsync(month, year, cancellationToken);

        if (!companyPerformanceResult.IsSuccess || companyPerformanceResult.Result == null)
            return ApiResponse<GetKpiResponse>.Failure(AppErrors.NotFound);

        var companyData = companyPerformanceResult.Result;

        decimal averageRating = 0m;
        decimal averageRatingPercentage = 0m;

        if (ratingResult.IsSuccess && ratingResult.Result.Any())
        {
            var avg = ratingResult.Result
                .Where(x => x.Rate.HasValue)
                .Select(x => (decimal)x.Rate.Value)
                .DefaultIfEmpty(0m)
                .Average();

            averageRating = Math.Round(avg, 2);
            averageRatingPercentage = Math.Round((averageRating / 5m) * 100m, 2);
        }

        decimal totalRevenue = companyData.FinancialSummary?.TotalRevenue ?? 0m;
        decimal totalExpenses = companyData.FinancialSummary?.TotalExpenses ?? 0m;
        decimal netProfit = companyData.FinancialSummary?.NetProfit ?? 0m;
        decimal netProfitMargin = companyData.FinancialSummary?.NetProfitMargin ?? 0m;
        decimal roi = companyData.FinancialRatios?.ROI ?? 0m;
        decimal collectionRate = companyData.OperationalIndicators?.CollectionRate ?? 0m;

        decimal turnoverRate = turnoverResult.IsSuccess ? turnoverResult.Result.TurnoverRate : 0m;
        decimal attendanceRate = 0m;
        if (attendanceResult.IsSuccess && attendanceResult.Result.Any())
        {
            var records = attendanceResult.Result;

            var validRecords = records
                .Where(x => x.DaysNumbers > 0)
                .Select(x => new
                {
                    Required = (decimal)x.DaysNumbers,
                    Actual = (decimal)(x.ActualDays ?? 0)
                })
                .ToList();

            if (validRecords.Any())
            {
                decimal avgRequired = validRecords.Average(x => x.Required);
                decimal avgActual = validRecords.Average(x => x.Actual);

                attendanceRate = avgRequired == 0 ? 0m : Math.Round((avgActual / avgRequired) * 100m, 2);

                if (attendanceRate > 100m)
                    attendanceRate = 100m;
            }
        }

        decimal averageInvoiceValue = 0m;
        if (companyData.RevenueExpensesAnalysis != null && companyData.RevenueExpensesAnalysis.Count > 0)
        {
            averageInvoiceValue = Math.Round(totalRevenue / companyData.RevenueExpensesAnalysis.Count, 2);
        }

        decimal inventoryTurnover = 0m;
        decimal overstockRatio = 0m;
        decimal inventoryAccuracy = 100m;

        try
        {
            var allItems = await _unitOfWork.Repository<Item>()
                .Query(x => !x.IsDeleted)
                .Select(x => new { x.Id, x.CurrentBalance })
                .ToListAsync(cancellationToken);

            var allItemIds = allItems.Select(x => x.Id).ToList();

            var oneYearAgo = DateTime.UtcNow.AddYears(-1).Date;
            var soldQuantities = await _unitOfWork.Repository<InvoiceItem>()
                .Query(x => x.Invoice != null
                            && x.Invoice.Date.HasValue
                            && x.Invoice.Date.Value >= oneYearAgo
                            && !x.Invoice.IsDeleted)

                .GroupBy(x => x.ItemId)
                .Select(g => new
                {
                    ItemId = g.Key,
                    TotalSoldQty = g.Sum(x => x.Quantity)
                })
                .ToListAsync(cancellationToken);

            decimal totalSoldQty = soldQuantities.Sum(x => (decimal?)x.TotalSoldQty ?? 0m);
            decimal totalInventory = allItems.Sum(x => (decimal?)x.CurrentBalance ?? 0m);
            decimal avgInventory = allItems.Count == 0 ? 0m : totalInventory / allItems.Count;

            inventoryTurnover = avgInventory == 0 ? 0m : Math.Round(totalSoldQty / avgInventory, 2);

            if (inactiveItemsResult.IsSuccess && inactiveItemsResult.Result.Any())
            {
                var inactive = inactiveItemsResult.Result;
                decimal stagnantInventory = inactive.Sum(x => (decimal?)x.CurrentBalance ?? 0m);

                overstockRatio = totalInventory == 0 ? 0m :
                    Math.Round((stagnantInventory / totalInventory) * 100m, 2);

                inventoryAccuracy = 100m - overstockRatio;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calculating inventory KPIs");
        }
        var kpiResponse = new GetKpiResponse
        {
            FromDate = DateOnly.FromDateTime(fromDateTime),
            ToDate = DateOnly.FromDateTime(toDateTime),

            Financial = new FinancialKpiResponse
            {
                TotalRevenue = totalRevenue,
                OperatingExpenses = totalExpenses,
                ActualNetProfit = netProfit,
                NetProfitMargin = netProfitMargin,
                ROI = roi,
                CollectionRate = collectionRate
            },
            Hr = new HrKpiResponse
            {
                TurnoverRate = turnoverRate,
                AttendanceRate = attendanceRate,
                AverageRating = averageRating,
                AverageRatingPercentage = averageRatingPercentage
            },
            Sales = new SalesKpiResponse
            {
                SalesGrowth = 0m,
                AverageInvoiceValue = averageInvoiceValue,
                TargetAchievement = 100m + (netProfitMargin / 2m),
                NewCustomers = 5,
                CustomerRetention = 60m
            },
            Inventory = new InventoryKpiResponse
            {
                InventoryTurnover = inventoryTurnover,
                OverstockRatio = overstockRatio,
                InventoryAccuracy = inventoryAccuracy
            },
            AnalysisSummary = new AnalysisSummaryResponse
            {
                Strengths = new List<string>
            {
                netProfitMargin >= 40m ? "هامش ربح ممتاز" : "هامش ربح جيد"
            },
                ImprovementAreas = new List<string>(),
                RedZoneIndicators = new List<string>()
            }
        };

        if (overstockRatio > 25m)
            kpiResponse.AnalysisSummary.ImprovementAreas.Add("نسبة المخزون الراكد مرتفعة");

        if (inventoryTurnover < 1m)
            kpiResponse.AnalysisSummary.RedZoneIndicators.Add("دوران المخزون منخفض");

        if (collectionRate < 50m)
            kpiResponse.AnalysisSummary.RedZoneIndicators.Add("معدل التحصيل منخفض");

        return ApiResponse<GetKpiResponse>.Success(AppErrors.Success, kpiResponse);
    }
}