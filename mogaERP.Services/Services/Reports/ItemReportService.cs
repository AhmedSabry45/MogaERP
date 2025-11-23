using Microsoft.Extensions.Logging;
using mogaERP.Domain.Contracts.Reports;
using mogaERP.Domain.Interfaces.Reports;
using System.Linq;

namespace mogaERP.Services.Services.Reports;
public class ItemReportService(IUnitOfWork unitOfWork, ILogger<ItemReportService> logger) : IItemReportService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly ILogger<ItemReportService> _logger = logger;

    // get item movement report
    public async Task<ApiResponse<ItemMovementResult>> GetItemMovementAsync(int id, GetItemMovementRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var item = await _unitOfWork.Repository<Item>()
                .Query(x => x.Id == id && !x.IsDeleted)
                .Include(x => x.Unit)
                .Include(x => x.Group)
                    .ThenInclude(g => g.MainGroup)
                .FirstOrDefaultAsync(cancellationToken);

            if (item == null)
                return ApiResponse<ItemMovementResult>.Failure(AppErrors.NotFound);

            var store = await _unitOfWork.Repository<Store>()
                .Query(x => x.Id == request.StoreId && !x.IsDeleted)
                .FirstOrDefaultAsync(cancellationToken);

            if (store == null)
                return ApiResponse<ItemMovementResult>.Failure(AppErrors.NotFound);

            var fromDate = request.FromDate.HasValue ? request.FromDate.Value.Date : DateTime.MinValue;
            var toDate = request.ToDate.HasValue ? request.ToDate.Value.Date.AddDays(1).AddTicks(-1) : DateTime.MaxValue;

            var receiptItems = await _unitOfWork.Repository<ReceiptPermissionItem>()
                .Query(x => x.ItemId == id &&
                           !x.ReceiptPermission.IsDeleted &&
                           x.ReceiptPermission.StoreId == request.StoreId &&
                           x.ReceiptPermission.PermissionDate >= fromDate &&
                           x.ReceiptPermission.PermissionDate <= toDate)
                .Include(x => x.ReceiptPermission)
                    .ThenInclude(r => r.Supplier)
                .ToListAsync(cancellationToken);

            var issueItems = await _unitOfWork.Repository<MaterialIssueItem>()
                .Query(x => x.ItemId == id &&
                           !x.MaterialIssuePermission.IsDeleted &&
                           x.MaterialIssuePermission.StoreId == request.StoreId &&
                           x.MaterialIssuePermission.PermissionDate >= fromDate &&
                           x.MaterialIssuePermission.PermissionDate <= toDate)
                .Include(x => x.MaterialIssuePermission)
                .ToListAsync(cancellationToken);

            var previousReceiptsQuantity = await _unitOfWork.Repository<ReceiptPermissionItem>()
                .Query(x => x.ItemId == id &&
                           x.ReceiptPermission.StoreId == request.StoreId &&
                           x.ReceiptPermission.PermissionDate < fromDate)
                .AsNoTracking()
                .SumAsync(x => x.Quantity, cancellationToken);

            var previousIssuesQuantity = await _unitOfWork.Repository<MaterialIssueItem>()
                .Query(x => x.ItemId == id &&
                           x.MaterialIssuePermission.StoreId == request.StoreId &&
                           x.MaterialIssuePermission.PermissionDate < fromDate)
                .AsNoTracking()
                .SumAsync(x => x.Quantity, cancellationToken);

            var openingBalance = item.OpeningBalance;
            var previousBalance = openingBalance + previousReceiptsQuantity - previousIssuesQuantity;

            var receiptsResponse = receiptItems.Select(x => new ReceiptItemsResponse
            {
                Date = x.ReceiptPermission.PermissionDate,
                DocumentNumber = x.ReceiptPermission.DocumentNumber,
                ReceiptNumber = x.ReceiptPermission.PermissionNumber,
                SupplierName = x.ReceiptPermission.Supplier?.Name ?? "",
                ReceiptType = x.ReceiptPermission.Type.ToString(),
                TotalReceiptsQuantity = x.Quantity,
                TotalPrice = x.Quantity * x.UnitPrice,
                UnitPrice = x.UnitPrice,
            }).OrderBy(x => x.Date).ToList();

            var issuesResponse = issueItems.Select(x => new IssueItemsResponse
            {
                Date = x.MaterialIssuePermission.PermissionDate,
                DocumentNumber = x.MaterialIssuePermission.DocumentNumber,
                IssueId = x.MaterialIssuePermission.PermissionNumber,
                IssueType = x.MaterialIssuePermission.Type.ToString(),
                TotalIssuesQuantity = x.Quantity,
                TotalPrice = x.Quantity * x.UnitPrice,
                UnitPrice = x.UnitPrice,
                InvoiceNumber = x.MaterialIssuePermission.DocumentNumber
            }).OrderBy(x => x.Date).ToList();

            var totalReceiptsQuantity = receiptsResponse.Sum(x => x.TotalReceiptsQuantity);
            var totalIssuesQuantity = issuesResponse.Sum(x => x.TotalIssuesQuantity);

            var result = new ItemMovementResult
            {
                ItemId = id,
                ItemName = item.Name,
                ItemGroupName = item.Group?.Name,
                ItemUnit = item.Unit?.Name,
                ItemIssues = issuesResponse,
                ItemReceipts = receiptsResponse,
                PreviousBalance = previousBalance,
                TotalItemIssues = totalIssuesQuantity,
                TotalItemReceipts = totalReceiptsQuantity,
                StoreName = store.Name
            };

            return ApiResponse<ItemMovementResult>.Success(AppErrors.Success, result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate item movement report for ItemId: {ItemId}, StoreId: {StoreId}, FromDate: {FromDate}, ToDate: {ToDate}", id, request.StoreId, request.FromDate, request.ToDate);
            return ApiResponse<ItemMovementResult>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<List<MostSellingItems>>> GetMostSellingItemAsync(
    DateTime fromDate,
    DateTime toDate,
    CancellationToken cancellationToken = default)
    {
        try
        {
            var invoices = await _unitOfWork.Repository<Invoice>()
                .Query(x => x.Date >= fromDate && x.Date <= toDate && !x.IsDeleted && x.Status != InvoiceStatus.Cancelled)
                .Include(x => x.Items)
                    .ThenInclude(ii => ii.Item)
                        .ThenInclude(i => i.Group)
                            .ThenInclude(g => g.MainGroup)
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            if (invoices == null || !invoices.Any())
                return ApiResponse<List<MostSellingItems>>.Failure(AppErrors.NotFound);

            var allInvoiceItems = invoices
                .SelectMany(inv => inv.Items)
                .Where(ii => ii.Item != null)
                .ToList();

            if (!allInvoiceItems.Any())
                return ApiResponse<List<MostSellingItems>>.Failure(AppErrors.NotFound);
            var groupedItems = allInvoiceItems
                .GroupBy(ii => new
                {
                    ii.ItemId,
                    ii.Item.Name,
                    MainGroup = ii.Item.Group!.MainGroup!.Name,
                    ItemGroup = ii.Item.Group!.Name
                })
                .Select(g => new MostSellingItems
                {
                    ItemId = g.Key.ItemId,
                    ItemName = g.Key.Name,
                    MainGroupName = g.Key.MainGroup,
                    ItemGroupName = g.Key.ItemGroup,
                    QuantitySold = (int)g.Sum(x => x.Quantity),
                    NumberInInvoices = g.Count(),
                    TotalSales = g.Sum(x => x.LineTotal)
                })
                .OrderByDescending(x => x.QuantitySold)
                .Take(5)
                .ToList();

            return ApiResponse<List<MostSellingItems>>.Success(AppErrors.Success, groupedItems);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "فشل في إنشاء تقرير الأصناف الأكثر مبيعًا من {FromDate} إلى {ToDate}", fromDate, toDate);
            return ApiResponse<List<MostSellingItems>>.Failure(AppErrors.NotFound);
        }
    }

    public async Task<ApiResponse<StoreIssuedReportResult>> GetStoreIssuedReportAsync(
        GetStoreIssuedReportRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var store = await _unitOfWork.Repository<Store>()
                .Query(x => x.Id == request.StoreId && !x.IsDeleted)
                .FirstOrDefaultAsync(cancellationToken);

            if (store == null)
                return ApiResponse<StoreIssuedReportResult>.Failure(AppErrors.NotFound);

            var fromDate = request.FromDate;
            var toDate = request.ToDate;

            var issueItemsQuery = _unitOfWork.Repository<MaterialIssueItem>()
                .Query(x =>
                    x.MaterialIssuePermission.StoreId == request.StoreId &&
                    x.MaterialIssuePermission.PermissionDate >= fromDate &&
                    x.MaterialIssuePermission.PermissionDate <= toDate &&
                    !x.MaterialIssuePermission.IsDeleted);

            if (!string.IsNullOrWhiteSpace(request.Type))
            {
                if (Enum.TryParse<MaterialIssueType>(request.Type, out var parsedType))
                    issueItemsQuery = issueItemsQuery.Where(x => x.MaterialIssuePermission.Type == parsedType);
            }

            issueItemsQuery = issueItemsQuery
                .Include(x => x.MaterialIssuePermission)
                .Include(x => x.Item);

            var issueItems = await issueItemsQuery.ToListAsync(cancellationToken);

            if (!issueItems.Any())
            {
                return ApiResponse<StoreIssuedReportResult>.Success(AppErrors.Success, new StoreIssuedReportResult
                {
                    StoreName = store.Name,
                    FromDate = fromDate,
                    ToDate = toDate,
                    Items = new List<StoreIssuedItemResponse>()
                });
            }

            string GetArabicType(MaterialIssueType type) =>
                type switch
                {
                    MaterialIssueType.Sales => "مبيعات",
                    MaterialIssueType.Waste => "هالك",
                    MaterialIssueType.Return => "مرتجع",
                    MaterialIssueType.Transfer => "تحويل لمخزن اخر",
                    MaterialIssueType.Department => "صرف أقسام",
                    _ => "غير محدد"
                };

            var itemsResponse = issueItems.Select(x => new StoreIssuedItemResponse
            {
                Date = x.MaterialIssuePermission.PermissionDate,
                PermissionNumber = x.MaterialIssuePermission.PermissionNumber,
                DocumentNumber = x.MaterialIssuePermission.DocumentNumber,
                ItemName = x.Item?.Name ?? "غير معروف",
                Unit = x.Unit,
                Quantity = x.Quantity,
                UnitPrice = x.UnitPrice,
                TotalPrice = x.TotalPrice,
                IssueType = GetArabicType(x.MaterialIssuePermission.Type),
                Notes = x.MaterialIssuePermission.Notes
            }).ToList();

            var totalQty = itemsResponse.Sum(x => x.Quantity);
            var totalValue = itemsResponse.Sum(x => x.TotalPrice);

            var result = new StoreIssuedReportResult
            {
                StoreName = store.Name,
                FromDate = fromDate,
                ToDate = toDate,
                TotalIssuedQuantity = totalQty,
                TotalIssuedValue = totalValue,
                Items = itemsResponse
            };

            return ApiResponse<StoreIssuedReportResult>.Success(AppErrors.Success, result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Failed to generate store issued report for StoreId: {StoreId}, FromDate: {FromDate}, ToDate: {ToDate}",
                request.StoreId, request.FromDate, request.ToDate);

            return ApiResponse<StoreIssuedReportResult>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<List<InactiveItemResponse>>> GetInactiveItemsReportAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var today = DateTime.UtcNow.Date;
            var fromDate = today.AddMonths(-3);
            var toDate = today;

            var allItems = await _unitOfWork.Repository<Item>()
                .Query(x => !x.IsDeleted)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    GroupName = x.GroupId != null ? x.Group.Name : null,
                    UnitName = x.Unit != null ? x.Unit.Name : null,
                    CurrentBalance = x.CurrentBalance,
                    x.Type
                })
                .ToListAsync(cancellationToken);

            var soldItemIds = await _unitOfWork.Repository<InvoiceItem>()
                .Query(x =>
                    x.Invoice != null &&
                    x.Invoice.Date.HasValue &&
                    x.Invoice.Date.Value >= fromDate &&
                    x.Invoice.Date.Value <= toDate &&
                    !x.Invoice.IsDeleted)
                .Select(x => x.ItemId)
                .Distinct()
                .ToListAsync(cancellationToken);

            var manufacturedItemIds = await _unitOfWork.Repository<ManufacturingOrderItem>()
                .Query(x =>
                    x.ManufacturingOrder != null &&
                    x.ManufacturingOrder.PlannedStartDate >= fromDate &&
                    x.ManufacturingOrder.PlannedStartDate <= toDate &&
                    !x.ManufacturingOrder.IsDeleted)
                .Select(x => x.ItemId)
                .Distinct()
                .ToListAsync(cancellationToken);

            var oneYearAgo = today.AddYears(-1);

            var lastSalesData = await _unitOfWork.Repository<InvoiceItem>()
                .Query(x =>
                    x.Invoice != null &&
                    x.Invoice.Date >= oneYearAgo &&
                    !x.Invoice.IsDeleted)
                .GroupBy(x => x.ItemId)
                .Select(g => new
                {
                    ItemId = g.Key,
                    LastInvoiceDate = g.Max(x => x.Invoice.Date),
                    SalesCount = g.Count(),
                    TotalSoldQuantity = g.Sum(x => x.Quantity)
                })
                .ToListAsync(cancellationToken);

            var manufacturingHistory = await _unitOfWork.Repository<ManufacturingOrderItem>()
                .Query(x =>
                    x.ManufacturingOrder != null &&
                    x.ManufacturingOrder.PlannedStartDate >= oneYearAgo &&
                    !x.ManufacturingOrder.IsDeleted)
                .GroupBy(x => x.ItemId)
                .Select(g => new
                {
                    ItemId = g.Key,
                    LastManufacturingDate = g.Max(x => x.ManufacturingOrder.PlannedStartDate),
                    ManufacturingUsageCount = g.Count(),
                    TotalUsedQuantity = g.Sum(x => x.QuantityRequired)
                })
                .ToListAsync(cancellationToken);

            var inactiveItems = allItems
                .Where(x =>
                    !soldItemIds.Contains(x.Id) &&
                    !manufacturedItemIds.Contains(x.Id) &&
                    x.CurrentBalance > 0
                )
                .Select(x =>
                {
                    var lastSaleData = lastSalesData.FirstOrDefault(s => s.ItemId == x.Id);
                    var lastManufData = manufacturingHistory.FirstOrDefault(m => m.ItemId == x.Id);

                    DateTime? lastUsedDate = null;
                    if (lastSaleData?.LastInvoiceDate != null && lastManufData?.LastManufacturingDate != null)
                    {
                        lastUsedDate = lastSaleData.LastInvoiceDate > lastManufData.LastManufacturingDate
                            ? lastSaleData.LastInvoiceDate
                            : lastManufData.LastManufacturingDate;
                    }
                    else if (lastSaleData?.LastInvoiceDate != null)
                    {
                        lastUsedDate = lastSaleData.LastInvoiceDate;
                    }
                    else if (lastManufData?.LastManufacturingDate != null)
                    {
                        lastUsedDate = lastManufData.LastManufacturingDate;
                    }

                    string inactivityType = "كلا النشاطين";
                    if (lastSaleData == null && lastManufData != null)
                        inactivityType = "مبيعات فقط";
                    else if (lastSaleData != null && lastManufData == null)
                        inactivityType = "تصنيع فقط";

                    return new InactiveItemResponse
                    {
                        ItemId = x.Id,
                        ItemName = x.Name,
                        GroupName = x.GroupName,
                        UnitName = x.UnitName,
                        CurrentBalance = x.CurrentBalance,
                        LastUsedDate = lastUsedDate,
                        LastInvoiceDate = lastSaleData?.LastInvoiceDate,
                        LastManufacturingDate = lastManufData?.LastManufacturingDate,
                        SalesCountLastYear = lastSaleData?.SalesCount ?? 0,
                        TotalSoldLastYear = lastSaleData?.TotalSoldQuantity ?? 0,
                        ManufacturingUsageCount = lastManufData?.ManufacturingUsageCount ?? 0,
                        TotalUsedInManufacturing = lastManufData?.TotalUsedQuantity ?? 0,
                        InactivityType = inactivityType,
                        DaysSinceLastUse = lastUsedDate.HasValue ? (today - lastUsedDate.Value.Date).Days : (int?)null
                    };
                })
                .OrderByDescending(x => x.DaysSinceLastUse)
                .ThenBy(x => x.ItemName)
                .ToList();

            return ApiResponse<List<InactiveItemResponse>>.Success(AppErrors.Success, inactiveItems);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate inactive items report");
            return ApiResponse<List<InactiveItemResponse>>.Failure(AppErrors.TransactionFailed);
        }
    }
}
