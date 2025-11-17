using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using mogaERP.Domain.Contracts.InventoryModule.MaterialIssues;
using mogaERP.Domain.Contracts.ManufacturingModule;
using mogaERP.Domain.Entities;
using mogaERP.Domain.Enums;
using mogaERP.Domain.Interfaces.AccountingModule;
using mogaERP.Domain.Interfaces.Common;
using mogaERP.Domain.Interfaces.InventoryModule;
using mogaERP.Domain.Interfaces.ManufacturingModule;
using mogaERP.Domain.Wrappers;
using mogaERP.Services.Services.AccountingModule;
using static mogaERP.Services.Specifications.ItemSpecification;
using static mogaERP.Services.Specifications.ManufacturingOrderSpecification;

namespace mogaERP.Services.Services.ManufacturingModule;

public class ManufacturingOrderService : IManufacturingOrderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IReceiptPermissionService _receiptPermissionService;
    private readonly IDailyRestrictionService _dailyRestrictionService;
    private readonly IMaterialIssuePermissionService _materialIssuePermissionService;
    private readonly ILogger<ManufacturingOrderService> _logger;

    public ManufacturingOrderService(
        IUnitOfWork unitOfWork,
        IDailyRestrictionService dailyRestrictionService,
        IReceiptPermissionService receiptPermissionService,
        IMaterialIssuePermissionService materialIssuePermissionService,
        ILogger<ManufacturingOrderService> logger)
    {
        _unitOfWork = unitOfWork;
        _dailyRestrictionService = dailyRestrictionService;
        _materialIssuePermissionService = materialIssuePermissionService;
        _logger = logger;
    }

    public async Task<ApiResponse<ItemStoreBalanceResponse>>
    GetItemStoreBalanceAsync(int itemId, int storeId, CancellationToken cancellationToken = default)
    {
        try
        {
            var spec = new ItemStoreBalanceSpecification(itemId, storeId);

            var batches = await _unitOfWork.Repository<ItemBatch>().ListAsync(spec, cancellationToken);

            if (!batches.Any())
            {
                return ApiResponse<ItemStoreBalanceResponse>.Success(
                    AppErrors.Success,
                    new ItemStoreBalanceResponse
                    {
                        ItemId = itemId,
                        StoreId = storeId,
                        AvailableQuantity = 0
                    }
                );
            }

            var totalAvailable = batches.Sum(b => b.RemainingQuantity);

            var response = new ItemStoreBalanceResponse
            {
                ItemId = itemId,
                StoreId = storeId,
                AvailableQuantity = totalAvailable
            };

            return ApiResponse<ItemStoreBalanceResponse>.Success(AppErrors.Success, response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error occurred while getting item balance for ItemId {ItemId} in StoreId {StoreId}",
                itemId, storeId);

            return ApiResponse<ItemStoreBalanceResponse>.Failure(AppErrors.TransactionFailed);
        }
    }


    public async Task<ApiResponse<ManufacturingOrderResponse>> CreateAsync(
           ManufacturingOrderRequest request,
           CancellationToken cancellationToken = default)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            // 1) Validate product
            var product = await _unitOfWork.Repository<Product>()
                .GetByIdAsync(request.ProductId, cancellationToken);

            if (product == null)
                return ApiResponse<ManufacturingOrderResponse>.Failure(
                    new ErrorModel("المنتج غير موجود", AppStatusCode.NotFound));

            // 2) Create Manufacturing Order
            var order = new ManufacturingOrder
            {
                OrderNumber = await GenerateManufacturingNumber(cancellationToken),
                ProductId = request.ProductId,
                Quantity = request.Quantity,
                PlannedStartDate = request.PlannedStartDate,
                PlannedEndDate = request.PlannedEndDate,
                IsUrgent = request.IsUrgent,
                OrderStatus = ManufacturingOrderStatus.InProgress,
                ManufacturingOrderItems = request.ManufacturingOrderItems.Select(i => new ManufacturingOrderItem
                {
                    ItemId = i.ItemId,
                    UnitId = i.UnitId,
                    QuantityRequired = i.QuantityRequired,
                    LossPercentage = i.LossPercentage,
                    Notes = i.Notes ?? string.Empty
                }).ToList()
            };

            await _unitOfWork.Repository<ManufacturingOrder>().AddAsync(order, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);

            // 3) Load Item + Unit to calculate costs
            foreach (var i in order.ManufacturingOrderItems)
            {
                i.Item = await _unitOfWork.Repository<Item>().GetByIdAsync(i.ItemId, cancellationToken);
                i.Unit = await _unitOfWork.Repository<ItemUnit>().GetByIdAsync(i.UnitId, cancellationToken);
            }

            decimal totalOrderValue = order.ManufacturingOrderItems
                .Sum(x => x.QuantityEffective * x.Item.AverageCost);

            decimal totalOperatingExpenses = (request.TotalOperatingExpenses / 100m) * totalOrderValue;
            decimal totalLaborCost = (request.TotalLaborCost / 100m) * totalOrderValue;

            // 4) Validate production store
            var productionStore = await _unitOfWork.Repository<Store>()
                .GetByIdAsync(request.ProductionStoreId, cancellationToken);

            if (productionStore == null)
                return ApiResponse<ManufacturingOrderResponse>.Failure(
                    new ErrorModel("المخزن غير موجود", AppStatusCode.NotFound));

            // 5) Create Daily Restriction
            var dailyRestriction = new DailyRestriction
            {
                RestrictionNumber = await _dailyRestrictionService.GenerateRestrictionNumberAsync(cancellationToken),
                DocumentNumber = order.OrderNumber,
                RestrictionType = RestrictionTypes.CompoundEntry,
                AccountingGuidance = AccountingGuidances.Stores,
                RestrictionDate = DateTime.Now,
                Description = $"أمر تصنيع رقم {order.OrderNumber}",
                Details = new List<DailyRestrictionDetail>
                {
                    new DailyRestrictionDetail
                    {
                        AccountId = productionStore.AccountId,
                        Debit = totalOperatingExpenses + totalLaborCost ,
                        Credit = 0,
                        Note = "من حساب مراقبة الإنتاج تحت التشغيل",
                        From = productionStore.Name,
                        To = "المصروفات التشغيلية"
                    },
                    new DailyRestrictionDetail
                    {
                        AccountId = 52, // TODO
                        Debit = 0,
                        Credit = totalOperatingExpenses,
                        Note = "مصروفات تشغيلية متنوعة",
                        From = "المصروفات التشغيلية",
                        To = productionStore.Name
                    },
                    new DailyRestrictionDetail
                    {
                        AccountId = 40, // TODO
                        Debit = 0,
                        Credit = totalLaborCost,
                        Note = "أجور عمال",
                        From = "أجور العمال",
                        To = productionStore.Name
                    }
                }
            };

            await _unitOfWork.Repository<DailyRestriction>().AddAsync(dailyRestriction, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);

            order.DailyRestrictionId = dailyRestriction.Id;
            _unitOfWork.Repository<ManufacturingOrder>().Update(order);
            await _unitOfWork.CompleteAsync(cancellationToken);

            // 6) Prepare Material Issue
            var permissionRequest = new MaterialIssuePermissionRequest
            {
                PermissionDate = DateTime.Now,
                StoreId = request.ProductionStoreId,
                Type = MaterialIssueType.Manufacturing.ToString(),
                Notes = $"إذن صرف مواد لأمر تصنيع رقم {order.OrderNumber}",
                Items = order.ManufacturingOrderItems.Select(i => new MaterialIssueItemRequest
                {
                    ItemId = i.ItemId,
                    Quantity = i.QuantityEffective,
                    Unit = i.Unit.Name,
                    UnitPrice = i.Item.AverageCost,
                    TotalPrice = i.QuantityEffective * i.Item.AverageCost
                }).ToList()
            };

            var materialIssueResult = await _materialIssuePermissionService.CreateForManufacturingAsync(
                permissionRequest,
                dailyRestriction,
                cancellationToken
            );

            if (!materialIssueResult.IsSuccess)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return ApiResponse<ManufacturingOrderResponse>.Failure(
                    new ErrorModel(materialIssueResult.Message, AppStatusCode.Failed));
            }

            // 7) Copy Product Operations to ManufacturingOrderOperation
            var productOperations = await _unitOfWork.Repository<ProductionOperationTemplate>()
                .ListAsync(new OperationByProductSpecification(product.Id), cancellationToken);

            var orderOperations = productOperations.OrderBy(o => o.Sequence).Select((op, index) => new ManufacturingOrderOperation
            {
                ManufacturingOrderId = order.Id,
                OperationId = op.Id,
                OperationName = op.OperationName,
                Sequence = op.Sequence,
                ExpectedHours = op.ExpectedHours,
                Status = index == 0 ? ManufacturingOperationStatus.InProgress : ManufacturingOperationStatus.Pending,
                StartedAt = index == 0 ? DateTime.Now : (DateTime?)null
            }).ToList();


            await _unitOfWork.Repository<ManufacturingOrderOperation>().AddRangeAsync(orderOperations, cancellationToken);

            await _unitOfWork.CompleteAsync(cancellationToken);

            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            // 8) Build response
            var response = new ManufacturingOrderResponse
            {
                Id = order.Id,
                ProductId = product.Id,
                ProductName = product.ProductName,
                Quantity = order.Quantity,
                IsUrgent = order.IsUrgent,
                OrderStatus = order.OrderStatus,
                PlannedStartDate = order.PlannedStartDate,
                PlannedEndDate = order.PlannedEndDate,
                DailyRestrictionId = dailyRestriction.Id,
                DailyRestrictionName = dailyRestriction.RestrictionNumber,
                Operations = orderOperations.Select(o => new ManufacturingOrderOperationResponse
                {
                    Id = o.Id,
                    OperationName = o.OperationName,
                    Sequence = o.Sequence,
                    ExpectedHours = o.ExpectedHours,
                    Status = o.Status,
                    StartedAt = o.StartedAt,
                    EndedAt = o.EndedAt
                }).ToList()
            };

            return ApiResponse<ManufacturingOrderResponse>.Success(AppErrors.Success, response);
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            _logger.LogError(ex, "Error creating Manufacturing Order");

            return ApiResponse<ManufacturingOrderResponse>.Failure(
                new ErrorModel("حدث خطأ أثناء إنشاء أمر التصنيع", AppStatusCode.Failed));
        }
    }

    public async Task<ApiResponse<PagedResponse<ManufacturingOrderResponse>>> GetAllAsync(SearchRequest request, CancellationToken cancellationToken = default)
    {
        var spec = new ManufacturingOrderSpecification(request);

        var orders = await _unitOfWork.Repository<ManufacturingOrder>()
            .ListAsync(spec, cancellationToken);

        var totalSpec = new ManufacturingOrderSpecification(request);
        totalSpec.DisablePagination();
        var totalCount = await _unitOfWork.Repository<ManufacturingOrder>()
            .CountBySpecAsync(totalSpec, cancellationToken);

        var data = new List<ManufacturingOrderResponse>();

        foreach (var order in orders)
        {
            data.Add(new ManufacturingOrderResponse
            {
                Id = order.Id,
                ProductId = order.ProductId,
                ProductName = order.Product.ProductName,
                Quantity = order.Quantity,
                PlannedStartDate = order.PlannedStartDate,
                PlannedEndDate = order.PlannedEndDate,
                ActualStartDate = order.ActualStartDate,
                ActualEndDate = order.ActualEndDate,
                IsUrgent = order.IsUrgent,
                OrderStatus = order.OrderStatus,
                DailyRestrictionId = order.DailyRestrictionId ?? 0,
                DailyRestrictionName = order.DailyRestriction?.RestrictionNumber ?? "",
                ManufacturingOrderItems = order.ManufacturingOrderItems.Select(i => new ManufacturingOrderItemResponse
                {
                    Id = i.Id,
                    ItemId = i.ItemId,
                    ItemName = i.Item.Name,
                    UnitId = i.UnitId,
                    UnitName = i.Unit.Name,
                    QuantityRequired = i.QuantityRequired,
                    QuantityEffective = i.QuantityEffective,
                    LossPercentage = i.LossPercentage,
                    Notes = i.Notes
                }).ToList()
            });
        }

        var pagedResponse = new PagedResponse<ManufacturingOrderResponse>(data, totalCount, request.PageNumber, request.PageSize);

        return ApiResponse<PagedResponse<ManufacturingOrderResponse>>.Success(AppErrors.Success, pagedResponse);
    }

    public async Task<ApiResponse<ManufacturingOrderResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var order = await _unitOfWork.Repository<ManufacturingOrder>()
            .Query()
            .Include(o => o.ManufacturingOrderItems)
                .ThenInclude(i => i.Item)
            .Include(o => o.ManufacturingOrderItems)
                .ThenInclude(i => i.Unit)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

        if (order == null)
            return ApiResponse<ManufacturingOrderResponse>.Failure(AppErrors.NotFound);

        var response = new ManufacturingOrderResponse
        {
            Id = order.Id,
            ProductId = order.ProductId,
            ProductName = order.Product?.ProductName ?? "",
            Quantity = order.Quantity,
            IsUrgent = order.IsUrgent,
            OrderStatus = order.OrderStatus,
            PlannedStartDate = order.PlannedStartDate,
            PlannedEndDate = order.PlannedEndDate,
            ManufacturingOrderItems = order.ManufacturingOrderItems.Select(i => new ManufacturingOrderItemResponse
            {
                Id = i.Id,
                ItemId = i.ItemId,
                ItemName = i.Item?.Name ?? "",
                UnitId = i.UnitId,
                UnitName = i.Unit?.Name ?? "",
                QuantityRequired = i.QuantityRequired,
                QuantityEffective = i.QuantityEffective,
                LossPercentage = i.LossPercentage,
                Notes = i.Notes
            }).ToList()
        };

        return ApiResponse<ManufacturingOrderResponse>.Success(AppErrors.Success, response);
    }


    public async Task<ApiResponse<string>> UpdateAsync(
        int orderId,
        ManufacturingOrderRequest request,
        CancellationToken cancellationToken = default)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var order = await _unitOfWork.Repository<ManufacturingOrder>()
                .GetByIdAsync(orderId, cancellationToken);

            if (order == null)
                return ApiResponse<string>.Failure(new ErrorModel("أمر التصنيع غير موجود", AppStatusCode.NotFound));

            var product = await _unitOfWork.Repository<Product>()
                .GetByIdAsync(request.ProductId, cancellationToken);

            if (product == null)
                return ApiResponse<string>.Failure(new ErrorModel("المنتج غير موجود", AppStatusCode.NotFound));

            order.ProductId = request.ProductId;
            order.Quantity = request.Quantity;
            order.PlannedStartDate = request.PlannedStartDate;
            order.PlannedEndDate = request.PlannedEndDate;
            order.IsUrgent = request.IsUrgent;
            order.OrderStatus = request.OrderStatus;

            var itemsToRemove = order.ManufacturingOrderItems
                .Where(oi => !request.ManufacturingOrderItems.Any(r => r.ItemId == oi.ItemId))
                .ToList();

            foreach (var item in itemsToRemove)
            {
                _unitOfWork.Repository<ManufacturingOrderItem>().Remove(item);
            }

            foreach (var reqItem in request.ManufacturingOrderItems)
            {
                var existingItem = order.ManufacturingOrderItems
                    .FirstOrDefault(oi => oi.ItemId == reqItem.ItemId);

                if (existingItem != null)
                {
                    existingItem.UnitId = reqItem.UnitId;
                    existingItem.QuantityRequired = reqItem.QuantityRequired;
                    existingItem.LossPercentage = reqItem.LossPercentage;
                    existingItem.Notes = reqItem.Notes;
                    _unitOfWork.Repository<ManufacturingOrderItem>().Update(existingItem);
                }
                else
                {
                    var newItem = new ManufacturingOrderItem
                    {
                        ItemId = reqItem.ItemId,
                        UnitId = reqItem.UnitId,
                        QuantityRequired = reqItem.QuantityRequired,
                        LossPercentage = reqItem.LossPercentage,
                        Notes = reqItem.Notes,
                        ManufacturingOrderId = order.Id
                    };
                    await _unitOfWork.Repository<ManufacturingOrderItem>().AddAsync(newItem, cancellationToken);
                }
            }

            _unitOfWork.Repository<ManufacturingOrder>().Update(order);
            await _unitOfWork.CompleteAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            var response = new ManufacturingOrderResponse
            {
                Id = order.Id,
                ProductId = product.Id,
                ProductName = product.ProductName,
                Quantity = order.Quantity,
                IsUrgent = order.IsUrgent,
                OrderStatus = order.OrderStatus,
                PlannedStartDate = order.PlannedStartDate,
                PlannedEndDate = order.PlannedEndDate,
                ManufacturingOrderItems = order.ManufacturingOrderItems.Select(i => new ManufacturingOrderItemResponse
                {
                    Id = i.Id,
                    ItemId = i.ItemId,
                    ItemName = i.Item.Name,
                    UnitId = i.UnitId,
                    UnitName = i.Unit.Name,
                    QuantityRequired = i.QuantityRequired,
                    QuantityEffective = i.QuantityEffective,
                    LossPercentage = i.LossPercentage,
                    Notes = i.Notes
                }).ToList()
            };

            return ApiResponse<string>.Success(AppErrors.Success);
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            _logger.LogError(ex, "Error updating Manufacturing Order");
            return ApiResponse<string>.Failure(new ErrorModel("حدث خطأ أثناء تحديث أمر التصنيع", AppStatusCode.Failed));
        }
    }
    public async Task<ApiResponse<string>> UpdateStatusAsync(
        int orderId,
        ManufacturingOrderStatus newStatus,
        CancellationToken cancellationToken = default)
    {
        var order = await _unitOfWork.Repository<ManufacturingOrder>()
            .GetByIdAsync(orderId, cancellationToken);

        if (order == null)
            return ApiResponse<string>.Failure(new ErrorModel("أمر التصنيع غير موجود", AppStatusCode.NotFound));

        var currentStatus = order.OrderStatus;

        if (!IsValidTransition(currentStatus, newStatus))
            return ApiResponse<string>.Failure(new ErrorModel(
                $"لا يمكن الانتقال من الحالة '{currentStatus}' إلى '{newStatus}'",
                AppStatusCode.Failed));

        order.OrderStatus = newStatus;

        _unitOfWork.Repository<ManufacturingOrder>().Update(order);
        await _unitOfWork.CompleteAsync(cancellationToken);

        return ApiResponse<string>.Success(AppErrors.Success);
    }

    //public async Task<ApiResponse<string> CompleteOperationAsync(int orderId, int operationId)
    //{
    //    var operationRepo = _unitOfWork.Repository<ManufacturingOrderOperation>();
    //    var orderRepo = _unitOfWork.Repository<ManufacturingOrder>();

    //    var order = await orderRepo.GetByIdAsync(orderId);
    //    if (order == null) return ApiResponse.Failure("أمر التصنيع غير موجود");

    //    var operation = await operationRepo.GetByIdAsync(operationId);
    //    if (operation == null) return ApiResponse.Failure("العملية غير موجودة");

    //    operation.Status = ManufacturingOperationStatus.Completed;
    //    operation.CompletedAt = DateTime.Now;
    //    operationRepo.Update(operation);

    //    var nextOperation = await operationRepo.FirstOrDefaultAsync(o =>
    //        o.ManufacturingOrderId == orderId &&
    //        o.Status == ManufacturingOperationStatus.Pending &&
    //        o.Sequence > operation.Sequence
    //    );

    //    if (nextOperation != null)
    //    {
    //        nextOperation.Status = ManufacturingOperationStatus.InProgress;
    //        nextOperation.StartedAt = DateTime.Now;
    //        operationRepo.Update(nextOperation);
    //    }
    //    else
    //    {
    //        order.OrderStatus = ManufacturingOrderStatus.Completed;
    //        orderRepo.Update(order);
    //    }

    //    await _unitOfWork.CompleteAsync();
    //}


    private bool IsValidTransition(ManufacturingOrderStatus current, ManufacturingOrderStatus next)
    {
        return current switch
        {
            ManufacturingOrderStatus.Draft => next is ManufacturingOrderStatus.Planned or ManufacturingOrderStatus.Cancelled,
            ManufacturingOrderStatus.Planned => next is ManufacturingOrderStatus.InProgress or ManufacturingOrderStatus.Cancelled,
            ManufacturingOrderStatus.InProgress => next is ManufacturingOrderStatus.Paused or ManufacturingOrderStatus.Completed or ManufacturingOrderStatus.Cancelled,
            ManufacturingOrderStatus.Paused => next is ManufacturingOrderStatus.InProgress or ManufacturingOrderStatus.Cancelled,
            ManufacturingOrderStatus.Completed => false, 
            ManufacturingOrderStatus.Cancelled => false,
            _ => false
        };
    }


    public async Task<ApiResponse<ManufacturingOrderOperationResponse>> CompleteOperationAsync(
        int orderId,
        int operationId,
        CancellationToken cancellationToken = default)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var orderRepo = _unitOfWork.Repository<ManufacturingOrder>();
            var opRepo = _unitOfWork.Repository<ManufacturingOrderOperation>();

            var order = await orderRepo.Query(o => o.Id == orderId)
            .Include(o => o.Product)
            .Include(o => o.ManufacturingOrderItems)
            .FirstOrDefaultAsync(cancellationToken);

            if (order == null)
                return ApiResponse<ManufacturingOrderOperationResponse>.Failure(AppErrors.TransactionFailed);

            var operation = await opRepo.GetByIdAsync(operationId, cancellationToken);
            if (operation == null || operation.IsDeleted)
                return ApiResponse<ManufacturingOrderOperationResponse>.Failure(AppErrors.TransactionFailed);

            operation.Status = ManufacturingOperationStatus.Completed;
            operation.EndedAt = DateTime.Now;
            opRepo.Update(operation);
            await _unitOfWork.CompleteAsync(cancellationToken);

            var nextOperation = await opRepo.Query(o => o.ManufacturingOrderId == orderId && o.Status == ManufacturingOperationStatus.Pending)
                .OrderBy(o => o.Sequence)
                .FirstOrDefaultAsync(cancellationToken);

            if (nextOperation != null)
            {
                nextOperation.Status = ManufacturingOperationStatus.InProgress;
                nextOperation.StartedAt = DateTime.Now;
                opRepo.Update(nextOperation);
                await _unitOfWork.CompleteAsync(cancellationToken);

                order.CurrentOperationName = nextOperation.OperationName;
                orderRepo.Update(order);
                await _unitOfWork.CompleteAsync(cancellationToken);

                await _unitOfWork.CommitTransactionAsync(cancellationToken);
                return ApiResponse<ManufacturingOrderOperationResponse>.Success(AppErrors.Success);
            }
            else
            {
                order.OrderStatus = ManufacturingOrderStatus.Completed;
                order.ActualEndDate = DateTime.Now;
                orderRepo.Update(order);
                await _unitOfWork.CompleteAsync(cancellationToken);

                if (order.ManufacturingOrderItems != null)
                {
                    foreach (var i in order.ManufacturingOrderItems)
                    {
                        i.Item = await _unitOfWork.Repository<Item>().GetByIdAsync(i.ItemId, cancellationToken);
                        i.Unit = await _unitOfWork.Repository<ItemUnit>().GetByIdAsync(i.UnitId, cancellationToken);
                    }
                }

                decimal materialCost = order.ManufacturingOrderItems?.Sum(i => i.QuantityEffective * (i.Item?.AverageCost ?? 0m)) ?? 0m;

                decimal overheadAndLabor = 0m;
                DailyRestriction? originalDR = null;
                if (order.DailyRestrictionId.HasValue)
                {
                    originalDR = await _unitOfWork.Repository<DailyRestriction>()
                        .GetByIdAsync(order.DailyRestrictionId.Value, cancellationToken);

                    if (originalDR != null)
                    {
                        if (originalDR.Details == null)
                            originalDR.Details = new List<DailyRestrictionDetail>();

                        overheadAndLabor = originalDR.Details
                            .Where(d => d.AccountId == productionStoreAccountIdPlaceholder())
                            .Sum(d => d.Debit) ?? 0m;
                    }
                }

                decimal totalCost = materialCost + overheadAndLabor;
                decimal unitCost = order.Quantity > 0 ? totalCost / order.Quantity : 0m;

                if (order.Product == null)
                    throw new Exception($"Product not assigned for manufacturing order {orderId}");
                
                var receiptPermission = new ReceiptPermission
                {
                    PermissionNumber = await GeneratePermissionNumber(cancellationToken),
                    DocumentNumber = order.OrderNumber,
                    PermissionDate = DateTime.Now,
                    StoreId = 5, // TODO
                    Type = ReceiptType.Manufacturing,
                    Notes = $"إذن استلام منتج تام لأمر تصنيع رقم {order.OrderNumber}",
                    Items = new List<ReceiptPermissionItem>
                {
                    new ReceiptPermissionItem
                    {
                        ItemId = order.Product.ItemId,
                        Quantity = order.Quantity,
                        UnitPrice = unitCost,
                        TotalPrice = unitCost * order.Quantity,
                        ProductionDate = DateTime.Now,
                        ExpiryDate = null
                    }
                },
                    TotalAmount = unitCost * order.Quantity,
                    PaidAmount = 0m,
                    RemainingAmount = unitCost * order.Quantity,
                    Payments = new List<ReceiptPayment>()
                };
                await _unitOfWork.Repository<ReceiptPermission>().AddAsync(receiptPermission, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                // تحديث المخزون والتكلفة المتوسطة
                foreach (var rItem in receiptPermission.Items)
                {
                    var item = await _unitOfWork.Repository<Item>().GetByIdAsync(rItem.ItemId, cancellationToken);
                    if (item == null) continue;

                    var batch = new ItemBatch
                    {
                        ItemId = item.Id,
                        BatchNumber = $"{item.Name}-{DateTime.Now:yyyy}-{DateTime.Now:yyyy}",
                        Quantity = rItem.Quantity,
                        RemainingQuantity = rItem.Quantity,
                        UnitCost = rItem.UnitPrice,
                        ProductionDate = rItem.ProductionDate,
                        ExpiryDate = rItem.ExpiryDate,
                        IsOpeningBalance = false,
                        ReceiptPermissionId = receiptPermission.Id,
                        IsDeleted = false
                    };

                    await _unitOfWork.Repository<ItemBatch>().AddAsync(batch, cancellationToken);

                    var lastAverage = await _unitOfWork.Repository<ItemAverageCost>()
                        .Query(x => x.ItemId == item.Id)
                        .OrderByDescending(x => x.AverageDate)
                        .FirstOrDefaultAsync(cancellationToken);

                    var oldQty = (decimal)item.CurrentBalance;
                    var oldAvgCost = lastAverage?.AverageCost ?? 0m;
                    var totalQty = oldQty + rItem.Quantity;
                    var weightedCost = totalQty == 0 ? rItem.UnitPrice : (oldQty * oldAvgCost + rItem.Quantity * rItem.UnitPrice) / totalQty;

                    var newAvgCost = new ItemAverageCost
                    {
                        ItemId = item.Id,
                        AverageCost = weightedCost,
                        AverageDate = DateTime.Now,
                    };
                    await _unitOfWork.Repository<ItemAverageCost>().AddAsync(newAvgCost, cancellationToken);

                    item.AverageCost = weightedCost;
                    item.CurrentBalance += (long)rItem.Quantity;
                    _unitOfWork.Repository<Item>().Update(item);
                }

                await _unitOfWork.CompleteAsync(cancellationToken);

                var fgStore = await _unitOfWork.Repository<Store>()
                    .GetByIdAsync(5, cancellationToken); // TODO

                if (fgStore == null)
                    throw new Exception("Finished goods store not found");

                var newDR = new DailyRestriction
                {
                    RestrictionNumber = await _dailyRestrictionService.GenerateRestrictionNumberAsync(cancellationToken),
                    RestrictionDate = DateTime.Now,
                    AccountingGuidance = AccountingGuidances.Stores,
                    RestrictionType = RestrictionTypes.DoubleEntry,
                    Description = $"قيد استلام منتج تام ناتج عن إتمام عملية التصنيع لأمر تصنيع رقم {order.OrderNumber}",
                    Details = new List<DailyRestrictionDetail>
                        {
                            new DailyRestrictionDetail
                            {
                                AccountId = GetFinishedGoodsStoreId(),
                                Debit = receiptPermission.TotalAmount,
                                Credit = 0,
                                Note = $"إضافة مخزون منتج تام: {order.Product.ProductName} بكمية {order.Quantity}",
                                From = "التصنيع",
                                To = fgStore.Name
                            },
                            new DailyRestrictionDetail
                            {
                                AccountId = productionStoreAccountIdPlaceholder(),
                                Debit = 0,
                                Credit = receiptPermission.TotalAmount,
                                Note = $"تكلفة الإنتاج للمنتج التام: {order.Product.ProductName}",
                                From = fgStore.Name,
                                To = "التصنيع"
                            }
                        }
                };

                await _unitOfWork.Repository<DailyRestriction>().AddAsync(newDR, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                receiptPermission.DailyRestrictionId = newDR.Id;
                _unitOfWork.Repository<ReceiptPermission>().Update(receiptPermission);
                await _unitOfWork.CompleteAsync(cancellationToken);

                await _unitOfWork.CommitTransactionAsync(cancellationToken);
                return ApiResponse<ManufacturingOrderOperationResponse>.Success(AppErrors.Success);
            }
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            _logger.LogError(ex, "Error completing operation");
            return ApiResponse<ManufacturingOrderOperationResponse>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<List<ManufacturingOrderProgressResponse>>> GetAllOrdersWithProgressAsync(CancellationToken cancellationToken = default)
    {
        var orders = await _unitOfWork.Repository<ManufacturingOrder>()
        .Query()
        .Include(o => o.Product)
        .OrderByDescending(o => o.PlannedStartDate)
        .ToListAsync(cancellationToken);

        var result = new List<ManufacturingOrderProgressResponse>();

        foreach (var order in orders)
        {
            var operations = await _unitOfWork.Repository<ManufacturingOrderOperation>()
                .Query(o => o.ManufacturingOrderId == order.Id && !o.IsDeleted)
                .OrderBy(o => o.Sequence)
                .ToListAsync(cancellationToken);

            var currentOperation = operations.FirstOrDefault(o => o.Status == ManufacturingOperationStatus.InProgress);
            var nextOperation = operations.FirstOrDefault(o => o.Status == ManufacturingOperationStatus.Pending);

            var totalOps = operations.Count;
            var completedOps = operations.Count(o => o.Status == ManufacturingOperationStatus.Completed);
            var progressPercentage = totalOps == 0 ? 0 : (completedOps * 100) / totalOps;

            result.Add(new ManufacturingOrderProgressResponse
            {
                CurrentOperationId = currentOperation?.Id ?? 0,
                OrderId = order.Id,
                ProductName = order.Product?.ProductName,
                Quantity = order.Quantity,
                PlannedStartDate = order.PlannedStartDate,
                PlannedEndDate = order.PlannedEndDate,
                CurrentOperationName = currentOperation?.OperationName,
                CurrentOperationStartTime = currentOperation?.StartedAt,
                PreviousOperationEndTime = currentOperation?.EndedAt,
                NextOperationName = nextOperation?.OperationName,
                ProgressPercentage = progressPercentage,
                OrderStatus = order.OrderStatus.ToString()
            });
        }

        return ApiResponse<List<ManufacturingOrderProgressResponse>>.Success(AppErrors.Success, result);
    }


    private async Task<string> GeneratePermissionNumber(CancellationToken cancellationToken)
    {
        var year = DateTime.Now.Year;
        var count = await _unitOfWork.Repository<ReceiptPermission>()
            .CountAsync(x => x.PermissionDate.HasValue && x.PermissionDate.Value.Year == year, cancellationToken);
        return $"MC-{year}-{(count + 1):D5}";
    }

    private async Task<string> GenerateManufacturingNumber(CancellationToken cancellationToken)
    {
        var year = DateTime.Now.Year;
        var count = await _unitOfWork.Repository<ManufacturingOrder>()
            .CountAsync(x => x.PlannedStartDate.HasValue && x.PlannedStartDate.Value.Year == year, cancellationToken);
        return $"MC-{year}-{(count + 1):D5}";
    }

    private int GetFinishedGoodsStoreId()
    {
        return 74; // TODO
    }

    private int productionStoreAccountIdPlaceholder()
    {
        return 101; // TODO
    }
}
