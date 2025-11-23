using Microsoft.Extensions.Logging;
using mogaERP.Domain.Contracts.ManufacturingModule;
using mogaERP.Domain.Interfaces.Common;
using mogaERP.Domain.Interfaces.Reports;
using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Services.Services.Reports;

public class ManufacturingReportService(IUnitOfWork unitOfWork, ILogger<ManufacturingReportService> logger)
    : IManufacturingReportService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly ILogger<ManufacturingReportService> _logger = logger;

    public async Task<ApiResponse<List<ManufacturingOrderReportResult>>> GetManufacturingOrdersReportAsync(
        GetManufacturingOrdersReportRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var fromDate = request.FromDate?.Date ?? DateTime.MinValue;
            var toDate = request.ToDate?.Date.AddDays(1).AddTicks(-1) ?? DateTime.MaxValue;

            var orders = await _unitOfWork.Repository<ManufacturingOrder>()
                .Query(x => x.PlannedStartDate >= fromDate && x.PlannedEndDate <= toDate)
                .Include(x => x.Product)
                .Include(x => x.Operations)
                .Include(x => x.ManufacturingOrderItems)
                .ToListAsync(cancellationToken);

            var now = DateTime.Now;

            var result = new List<ManufacturingOrderReportResult>();

            foreach (var mo in orders)
            {
                var opReports = mo.Operations
                    .OrderBy(o => o.Sequence)
                    .Select(op =>
                    {
                        double actualHours = 0;
                        if (op.EndedAt.HasValue && op.StartedAt.HasValue)
                        {
                            actualHours = (op.EndedAt.Value - op.StartedAt.Value).TotalHours;
                        }
                        double expectedHours = op.ExpectedHours ?? 0;

                        double efficiency = 0;
                        if (actualHours > 0)
                            efficiency = (expectedHours / actualHours) * 100;

                        int completion = 0;
                        var statusStr = op.Status.ToString();
                        if (statusStr.Equals("Done", StringComparison.OrdinalIgnoreCase) ||
                            statusStr.Equals("Completed", StringComparison.OrdinalIgnoreCase))
                            completion = 100;
                        else if (statusStr.Equals("InProgress", StringComparison.OrdinalIgnoreCase) ||
                                 statusStr.Equals("Running", StringComparison.OrdinalIgnoreCase))
                            completion = 50;
                        else
                            completion = 0;

                        return new ManufacturingOrderOperationReport
                        {
                            OperationName = op.OperationName,
                            Sequence = op.Sequence,
                            ExpectedHours = Math.Round(expectedHours, 6),
                            ActualHours = Math.Round(actualHours, 6),
                            StartedAt = op.StartedAt,
                            EndedAt = op.EndedAt,
                            Status = statusStr,
                            CompletionPercentage = completion,
                            EfficiencyPercentage = Math.Round(efficiency, 6),
                        };
                    })
                    .ToList();

                double totalExpectedHours = opReports.Sum(o => o.ExpectedHours);
                double totalActualHours = opReports.Sum(o => o.ActualHours);

                var totalOperations = opReports.Count;
                var completedOperations = opReports.Count(o =>
                    o.CompletionPercentage >= 100);
                int progressPercentage = totalOperations == 0 ? 0 : (int)Math.Round((double)completedOperations / totalOperations * 100);

                double totalEfficiencyPercentage;
                if (totalActualHours <= 0)
                {
                    totalEfficiencyPercentage = totalExpectedHours == 0 ? 0 : double.PositiveInfinity;
                }
                else
                {
                    totalEfficiencyPercentage = (totalExpectedHours / totalActualHours) * 100;
                }

                bool isFinished = mo.ActualEndDate.HasValue;
                bool isDelayed = false;
                if (mo.PlannedEndDate.HasValue)
                {
                    if (isFinished)
                        isDelayed = mo.ActualEndDate.Value > mo.PlannedEndDate.Value;
                    else
                        isDelayed = now > mo.PlannedEndDate.Value;
                }

                var report = new ManufacturingOrderReportResult
                {
                    OrderNumber = mo.OrderNumber,
                    ProductName = mo.Product?.ProductName ?? string.Empty,
                    QuantityPlanned = mo.RequiredQuantity,
                    QuantityProduced = mo.ProducedQuantity ?? 0,

                    PlannedStartDate = mo.PlannedStartDate,
                    PlannedEndDate = mo.PlannedEndDate,
                    ActualStartDate = mo.ActualStartDate,
                    ActualEndDate = mo.ActualEndDate,

                    CurrentOperationName = mo.CurrentOperationName ?? string.Empty,

                    ProgressPercentage = progressPercentage,
                    TotalExpectedHours = Math.Round(totalExpectedHours, 6),
                    TotalActualHours = Math.Round(totalActualHours, 6),
                    TotalEfficiencyPercentage = double.IsPositiveInfinity(totalEfficiencyPercentage)
                        ? double.MaxValue
                        : Math.Round(totalEfficiencyPercentage, 6),
                    IsDelayed = isDelayed,
                    Operations = opReports
                };

                result.Add(report);
            }

            return ApiResponse<List<ManufacturingOrderReportResult>>.Success(AppErrors.Success, result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate manufacturing orders report from {FromDate} to {ToDate}", request.FromDate, request.ToDate);
            return ApiResponse<List<ManufacturingOrderReportResult>>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<List<MaterialConsumptionReportResult>>> GetMaterialConsumptionReportAsync(
            GetMaterialConsumptionReportRequest request,
            CancellationToken cancellationToken = default)
    {
        try
        {
            var fromDate = request.FromDate?.Date ?? DateTime.MinValue;
            var toDate = request.ToDate?.Date.AddDays(1).AddTicks(-1) ?? DateTime.MaxValue;

            var store = await _unitOfWork.Repository<Store>()
                .GetByIdAsync(request.StoreId, cancellationToken);

            if (store == null)
                return ApiResponse<List<MaterialConsumptionReportResult>>.Failure(AppErrors.NotFound);

            var orders = await _unitOfWork.Repository<ManufacturingOrder>()
                .Query(x => x.PlannedStartDate >= fromDate && x.PlannedEndDate <= toDate)
                .Include(x => x.Product)
                .Include(x => x.ManufacturingOrderItems)
                    .ThenInclude(i => i.Item)
                .Include(x => x.ManufacturingOrderItems)
                    .ThenInclude(i => i.Unit)
                .ToListAsync(cancellationToken);

            var report = orders.Select(mo =>
            {
                var groupedMaterials = mo.ManufacturingOrderItems
                    .GroupBy(i => new { i.Item.Name })
                    .Select(g => {
                        var totalRequired = g.Sum(x => x.QuantityRequired);
                        var totalEffective = g.Sum(x => x.QuantityEffective);
                        var lossPercentage = totalRequired == 0 ? 0 : ((totalRequired - totalEffective) / totalRequired) * 100;
                        var consumptionEfficiency = totalRequired == 0 ? 0 : (totalEffective / totalRequired) * 100;

                        var unitCost = g.First().Item.PriceAfterTax;
                        var totalCost = totalEffective * unitCost;

                        return new MaterialConsumptionItem
                        {
                            ItemName = g.Key.Name,
                            UnitName = g.Key.Name,
                            QuantityRequired = totalRequired,
                            QuantityEffective = totalEffective,
                            LossPercentage = Math.Round(lossPercentage, 2),
                            ConsumptionEfficiency = Math.Round(consumptionEfficiency, 2),
                            UnitCost = unitCost,
                            TotalCost = totalCost
                        };
                    }).ToList();

                var totalMaterialsCost = groupedMaterials.Sum(m => m.TotalCost);

                return new MaterialConsumptionReportResult
                {
                    OrderNumber = mo.OrderNumber,
                    ProductName = mo.Product.ProductName,
                    StoreName = store.Name,
                    TotalMaterialsCost = totalMaterialsCost,
                    Materials = groupedMaterials
                };
            }).ToList();

            return ApiResponse<List<MaterialConsumptionReportResult>>.Success(AppErrors.Success, report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate final material consumption report for StoreId: {StoreId}, FromDate: {FromDate}, ToDate: {ToDate}", request.StoreId, request.FromDate, request.ToDate);
            return ApiResponse<List<MaterialConsumptionReportResult>>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<List<OperationsReportResult>>> GetOperationsReportAsync(
        GetOperationsReportRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var fromDate = request.FromDate?.Date ?? DateTime.MinValue;
            var toDate = request.ToDate?.Date.AddDays(1).AddTicks(-1) ?? DateTime.MaxValue;

            var orders = await _unitOfWork.Repository<ManufacturingOrder>()
                .Query(x => (x.PlannedStartDate >= fromDate && x.PlannedEndDate <= toDate))
                .Include(x => x.Product)
                .Include(x => x.Operations)
                .Include(x => x.ManufacturingOrderItems)
                .ToListAsync(cancellationToken);

            var report = orders.Select(mo =>
            {
                decimal quantityProduced = mo.ManufacturingOrderItems.Sum(i => i.QuantityEffective);

                var ops = mo.Operations.OrderBy(o => o.Sequence).Select(o =>
                {
                    double? actualHours = null;
                    if (o.StartedAt.HasValue && o.EndedAt.HasValue)
                        actualHours = (o.EndedAt.Value - o.StartedAt.Value).TotalHours;

                    decimal completion = o.Status switch
                    {
                        ManufacturingOperationStatus.Completed => 100m,
                        ManufacturingOperationStatus.InProgress => 50m,
                        _ => 0m
                    };

                    decimal efficiency = 0m;
                    if (actualHours.HasValue && o.ExpectedHours.HasValue && o.ExpectedHours > 0)
                        efficiency = (decimal)o.ExpectedHours.Value / (decimal)actualHours.Value * 100;

                    return new OperationDetail
                    {
                        OperationName = o.OperationName,
                        Sequence = o.Sequence,
                        ExpectedHours = o.ExpectedHours,
                        ActualHours = actualHours,
                        StartedAt = o.StartedAt,
                        EndedAt = o.EndedAt,
                        Status = o.Status.ToString(),
                        CompletionPercentage = completion,
                        EfficiencyPercentage = efficiency,
                        Notes = ""
                    };
                }).ToList();

                return new OperationsReportResult
                {
                    OrderNumber = mo.OrderNumber,
                    ProductName = mo.Product.ProductName,
                    QuantityPlanned = mo.RequiredQuantity,
                    QuantityProduced = mo.ProducedQuantity ?? 0,
                    PlannedStartDate = mo.PlannedStartDate,
                    PlannedEndDate = mo.PlannedEndDate,
                    ActualStartDate = mo.ActualStartDate,
                    ActualEndDate = mo.ActualEndDate,
                    CurrentOperationName = mo.CurrentOperationName,
                    Operations = ops
                };
            }).ToList();

            return ApiResponse<List<OperationsReportResult>>.Success(AppErrors.Success, report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate operations report");
            return ApiResponse<List<OperationsReportResult>>.Failure(AppErrors.TransactionFailed);
        }
    }
}