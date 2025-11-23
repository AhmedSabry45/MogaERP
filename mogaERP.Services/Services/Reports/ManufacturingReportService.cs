using Microsoft.Extensions.Logging;
using mogaERP.Domain.Contracts.ManufacturingModule;
using mogaERP.Domain.Interfaces.Common;
using mogaERP.Domain.Interfaces.Reports;
using System;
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

            var result = orders.Select(mo => new ManufacturingOrderReportResult
            {
                OrderNumber = mo.OrderNumber,
                ProductName = mo.Product.ProductName,
                QuantityPlanned = mo.Quantity,
                QuantityProduced = mo.ManufacturingOrderItems.Sum(i => i.QuantityEffective),
                PlannedStartDate = mo.PlannedStartDate,
                PlannedEndDate = mo.PlannedEndDate,
                ActualStartDate = mo.ActualStartDate,
                ActualEndDate = mo.ActualEndDate,
                CurrentOperationName = mo.CurrentOperationName,
                Operations = mo.Operations.Select(op => new ManufacturingOrderOperationReport
                {
                    OperationName = op.OperationName,
                    Sequence = op.Sequence,
                    ExpectedHours = op.ExpectedHours,
                    StartedAt = op.StartedAt,
                    EndedAt = op.EndedAt,
                    Status = op.Status.ToString()
                }).OrderBy(o => o.Sequence).ToList()
            }).ToList();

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

            var report = orders.Select(mo => new MaterialConsumptionReportResult
            {
                OrderNumber = mo.OrderNumber,
                ProductName = mo.Product.ProductName,
                StoreName = store.Name,
                Materials = mo.ManufacturingOrderItems.Select(i => new MaterialConsumptionItem
                {
                    ItemName = i.Item.Name,
                    UnitName = i.Unit.Name,
                    QuantityRequired = i.QuantityRequired,
                    QuantityEffective = i.QuantityEffective,
                    LossPercentage = i.LossPercentage
                }).ToList()
            }).ToList();

            return ApiResponse<List<MaterialConsumptionReportResult>>.Success(AppErrors.Success, report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate material consumption report for StoreId: {StoreId}, FromDate: {FromDate}, ToDate: {ToDate}", request.StoreId, request.FromDate, request.ToDate);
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
                    QuantityPlanned = mo.Quantity,
                    QuantityProduced = quantityProduced,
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