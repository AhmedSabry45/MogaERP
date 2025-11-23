using Microsoft.Extensions.Logging;
using mogaERP.Domain.Contracts.ManufacturingModule;
using mogaERP.Domain.Entities;
using mogaERP.Domain.Interfaces.ManufacturingModule;
using mogaERP.Services.Specifications.ManufacturingModule;
using System.Text.RegularExpressions;

namespace mogaERP.Services.Services.ManufacturingModule;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ProductService> _logger;

    public ProductService(IUnitOfWork unitOfWork, ILogger<ProductService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ApiResponse<ProductResponse>> CreateAsync(ProductRequest request, CancellationToken cancellationToken = default)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            if (string.IsNullOrWhiteSpace(request.ProductName))
                return ApiResponse<ProductResponse>.Failure(new ErrorModel("اسم المنتج مطلوب", AppStatusCode.Failed));

            if (request.UnitId <= 0)
                return ApiResponse<ProductResponse>.Failure(new ErrorModel("وحدة القياس مطلوبة", AppStatusCode.Failed));

            var item = new Item
            {
                Name = request.ProductName.Trim(),
                UnitId = request.UnitId,
                Type = ItemType.Product,
                HasBarcode = false,
                IsGroupHead = false,
                OpeningBalance = 0,
                CurrentBalance = 0,
                AverageCost = 0,
                Cost = 0,
                SalesTax = 0,
                Price = 0,
                GroupId = request.GroupId,
                HasExpiryDate = request.HasExpiryDate,
            };

            await _unitOfWork.Repository<Item>().AddAsync(item, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);

            var product = new Product
            {
                ProductName = request.ProductName.Trim(),
                UnitId = request.UnitId,
                ItemId = item.Id,
                GroupId = request.GroupId
            };

            if (request.BillOfMaterials?.Any() == true)
            {
                foreach (var bom in request.BillOfMaterials)
                {
                    product.BillOfMaterials.Add(new BillOfMaterial
                    {
                        ItemId = bom.ItemId,
                        Quantity = bom.Quantity,
                        UnitId = bom.UnitId,
                        LossPercentage = bom.LossPercentage,
                        Notes = bom.Notes
                    });
                }
            }

            if (request.Operations?.Any() == true)
            {
                foreach (var op in request.Operations.OrderBy(o => o.Sequence))
                {
                    product.Operations.Add(new ProductionOperationTemplate
                    {
                        OperationName = op.OperationName.Trim(),
                        Sequence = op.Sequence,
                        ExpectedHours = op.ExpectedHours
                    });
                }
            }

            await _unitOfWork.Repository<Product>().AddAsync(product, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);

            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            var response = await BuildProductResponseAsync(product, cancellationToken);
            return ApiResponse<ProductResponse>.Success(AppErrors.AddSuccess, response);
        }
        catch (Exception)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            return ApiResponse<ProductResponse>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<string>> UpdateAsync(int id, ProductRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Starting update for Product Id={Id}", id);
            _logger.LogInformation("Request payload: {@Request}", request);

            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            var productRepo = _unitOfWork.Repository<Product>();
            var bomRepo = _unitOfWork.Repository<BillOfMaterial>();
            var opRepo = _unitOfWork.Repository<ProductionOperationTemplate>();
            var itemRepo = _unitOfWork.Repository<Item>();

            // Fetch product
            var product = await productRepo.GetByIdAsync(id, cancellationToken);
            if (product == null || product.IsDeleted)
            {
                _logger.LogWarning("Product not found or deleted. Id={Id}", id);
                return ApiResponse<string>.Failure(AppErrors.NotFound);
            }
            if (product.Item != null)
            {
                product.Item.GroupId = request.GroupId;
            }
            else
            {
                _logger.LogWarning("Product.Item is null for ProductId={Id}", id);
            }
            // Validate data
            if (string.IsNullOrWhiteSpace(request.ProductName))
            {
                _logger.LogWarning("Product name is empty");
                return ApiResponse<string>.Failure(new ErrorModel("Product name is required", AppStatusCode.Failed));
            }

            if (request.UnitId <= 0)
            {
                _logger.LogWarning("Invalid UnitId: {UnitId}", request.UnitId);
                return ApiResponse<string>.Failure(new ErrorModel("Unit is required", AppStatusCode.Failed));
            }

            // Update product
            product.ProductName = request.ProductName.Trim();
            product.UnitId = request.UnitId;
            product.GroupId = request.GroupId;
            productRepo.Update(product);
            _logger.LogInformation("Product updated successfully");

            // Update related Item
            var item = await itemRepo.GetByIdAsync(product.ItemId, cancellationToken);
            if (item != null)
            {
                item.Name = request.ProductName.Trim();
                item.UnitId = request.UnitId;
                item.GroupId = request.GroupId;
                itemRepo.Update(item);
                _logger.LogInformation("Related Item updated, ItemId={ItemId}", item.Id);
            }

            // Remove old BOMs (detached)
            var oldBoms = (await bomRepo.ListAsync(new BillOfMaterialSpecification(id, asNoTracking: true), cancellationToken))
                            .ToList();
            _logger.LogInformation("Old BOM count: {Count}", oldBoms.Count);
            foreach (var oldBom in oldBoms)
            {
                bomRepo.Remove(new BillOfMaterial { Id = oldBom.Id });
            }

            // Add new BOMs
            if (request.BillOfMaterials?.Any() == true)
            {
                foreach (var bom in request.BillOfMaterials)
                {
                    await bomRepo.AddAsync(new BillOfMaterial
                    {
                        ProductId = id,
                        ItemId = bom.ItemId,
                        UnitId = bom.UnitId,
                        Quantity = bom.Quantity,
                        LossPercentage = bom.LossPercentage,
                        Notes = bom.Notes
                    }, cancellationToken);
                }
                _logger.LogInformation("{Count} new BOMs added", request.BillOfMaterials.Count);
            }

            // Remove old Operations (detached)
            var oldOps = (await opRepo.ListAsync(new ProductionOperationTemplateSpecification(id, asNoTracking: true), cancellationToken))
                          .ToList();

            _logger.LogInformation("Old operations count: {Count}", oldOps.Count);

            foreach (var oldOp in oldOps)
            {
                // تحقق إذا كانت العملية مستخدمة في أي ManufacturingOrderOperation
                var isUsed = await _unitOfWork.Repository<ManufacturingOrderOperation>()
                                               .AnyAsync(mo => mo.OperationId == oldOp.Id, cancellationToken);

                if (!isUsed)
                {
                    // حذف العملية فقط إذا لم تكن مستخدمة
                    opRepo.Remove(new ProductionOperationTemplate { Id = oldOp.Id });
                    _logger.LogInformation("Deleted Operation Id={Id}", oldOp.Id);
                }
                else
                {
                    _logger.LogWarning("Cannot delete Operation Id={Id} because it is used in ManufacturingOrderOperation", oldOp.Id);
                }
            }



            // Add new Operations
            if (request.Operations?.Any() == true)
            {
                foreach (var op in request.Operations.OrderBy(o => o.Sequence))
                {
                    await opRepo.AddAsync(new ProductionOperationTemplate
                    {
                        ProductId = id,
                        OperationName = op.OperationName.Trim(),
                        Sequence = op.Sequence,
                        ExpectedHours = op.ExpectedHours
                    }, cancellationToken);
                }
                _logger.LogInformation("{Count} new operations added", request.Operations.Count);
            }

            // Save changes
            await _unitOfWork.CompleteAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);
            _logger.LogInformation("All changes committed successfully");

            return ApiResponse<string>.Success(AppErrors.UpdateSuccess);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while updating Product Id={Id}", id);
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
        }
    }


    public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var productRepo = _unitOfWork.Repository<Product>();
            var product = await productRepo.GetByIdAsync(id, cancellationToken);

            if (product == null)
                return ApiResponse<string>.Failure(AppErrors.NotFound);

            if (!product.IsDeleted)
            {
                var hasManufacturingOrders = await _unitOfWork.Repository<ManufacturingOrder>()
                    .AnyAsync(m => m.ProductId == id && !m.IsDeleted, cancellationToken);

                if (hasManufacturingOrders)
                    return ApiResponse<string>.Failure(new ErrorModel(
                        "لا يمكن حذف المنتج لوجود أوامر تصنيع مرتبطة به", AppStatusCode.Failed));

                var bomComponents = await _unitOfWork.Repository<BillOfMaterial>()
                    .ListAsync(new BillOfMaterialSpecification(id), cancellationToken);

                var bomItemIds = bomComponents.Select(b => b.ItemId).ToList();

                var productItemUsed = await _unitOfWork.Repository<MaterialIssueItem>()
                    .AnyAsync(i =>
                        i.ItemId == product.ItemId &&
                        !i.MaterialIssuePermission.IsDeleted,
                        cancellationToken);

                if (productItemUsed)
                    return ApiResponse<string>.Failure(new ErrorModel(
                        "لا يمكن حذف المنتج لأنه تم صرفه في إذون صرف خامات", AppStatusCode.Failed));

                var bomItemUsed = await _unitOfWork.Repository<MaterialIssueItem>()
                    .AnyAsync(i =>
                        bomItemIds.Contains(i.ItemId) &&
                        !i.MaterialIssuePermission.IsDeleted,
                        cancellationToken);

                if (bomItemUsed)
                    return ApiResponse<string>.Failure(new ErrorModel(
                        "لا يمكن حذف المنتج لأنه تم صرف خامات خاصة به", AppStatusCode.Failed));

                var receiptRepo = _unitOfWork.Repository<ReceiptPermissionItem>();
                var productReceived = await receiptRepo
                    .AnyAsync(i => i.ItemId == product.ItemId && !i.ReceiptPermission.IsDeleted, cancellationToken);

                if (productReceived)
                    return ApiResponse<string>.Failure(new ErrorModel(
                        "لا يمكن حذف المنتج لأنه تم استلام إنتاج له", AppStatusCode.Failed));
            }


            product.IsDeleted = !product.IsDeleted;

            await _unitOfWork.BeginTransactionAsync(cancellationToken);
            productRepo.Update(product);
            await _unitOfWork.CompleteAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return ApiResponse<string>.Success(AppErrors.DeleteSuccess);
        }
        catch (Exception)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<ProductResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            return ApiResponse<ProductResponse>.Failure(new ErrorModel("رقم المنتج غير صالح", AppStatusCode.Failed));

        var product = await _unitOfWork.Repository<Product>()
            .GetEntityWithSpecAsync(new ProductSpecification(id), cancellationToken);

        if (product == null)
            return ApiResponse<ProductResponse>.Failure(AppErrors.NotFound);

        var response = await BuildProductResponseAsync(product, cancellationToken);
        return ApiResponse<ProductResponse>.Success(AppErrors.Success, response);
    }

    public async Task<ApiResponse<PagedResponse<ProductResponse>>> GetAllAsync(SearchRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var spec = new ProductSpecification(request);
            var countSpec = new ProductSpecification(request);
            countSpec.DisablePagination();

            var products = await _unitOfWork.Repository<Product>().ListAsync(spec, cancellationToken);
            var totalCount = await _unitOfWork.Repository<Product>().CountBySpecAsync(countSpec, cancellationToken);

            var data = new List<ProductResponse>();
            foreach (var p in products)
                data.Add(await BuildProductResponseAsync(p, cancellationToken, includeBom: false));

            var pagedResponse = new PagedResponse<ProductResponse>(data, totalCount, request.PageNumber, request.PageSize);
            return ApiResponse<PagedResponse<ProductResponse>>.Success(AppErrors.Success, pagedResponse);
        }
        catch (Exception)
        {
            return ApiResponse<PagedResponse<ProductResponse>>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<string>> UpdateBillOfMaterialsAsync(int productId, List<BillOfMaterialRequest> request, CancellationToken cancellationToken = default)
    {
        try
        {
            var product = await _unitOfWork.Repository<Product>().GetByIdAsync(productId, cancellationToken);
            if (product == null || product.IsDeleted)
                return ApiResponse<string>.Failure(AppErrors.NotFound);

            var bomRepo = _unitOfWork.Repository<BillOfMaterial>();
            var spec = new BillOfMaterialSpecification(productId);
            var existing = await bomRepo.ListAsync(spec, cancellationToken);

            if (existing.Any())
                bomRepo.RemoveRange(existing);

            if (request?.Any() == true)
            {
                foreach (var bom in request)
                {
                    await bomRepo.AddAsync(new BillOfMaterial
                    {
                        ProductId = productId,
                        ItemId = bom.ItemId,
                        Quantity = bom.Quantity,
                        LossPercentage = bom.LossPercentage,
                        Notes = bom.Notes
                    }, cancellationToken);
                }
            }

            await _unitOfWork.BeginTransactionAsync(cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return ApiResponse<string>.Success(AppErrors.UpdateSuccess);
        }
        catch (Exception)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<List<BillOfMaterialResponse>>> GetBillOfMaterialsByProductIdAsync(int productId, CancellationToken cancellationToken = default)
    {
        var spec = new BillOfMaterialSpecification(productId);
        var boms = await _unitOfWork.Repository<BillOfMaterial>().ListAsync(spec, cancellationToken);

        var data = boms.Select(x => new BillOfMaterialResponse
        {
            Id = x.Id,
            ItemId = x.ItemId,
            ItemName = x.Item?.Name,
            Quantity = x.Quantity,
            LossPercentage = x.LossPercentage,
            Notes = x.Notes
        }).ToList();

        return ApiResponse<List<BillOfMaterialResponse>>.Success(AppErrors.Success, data);
    }

    //Helpers
    private async Task<ProductResponse> BuildProductResponseAsync(Product product, CancellationToken cancellationToken, bool includeBom = true , bool includeSequence = true)
    {
        var response = new ProductResponse
        {
            Id = product.Id,
            ProductName = product.ProductName,
            ItemId = product.Item.Id,
            UnitId = product.UnitId,
            UnitName = product?.Unit?.Name,
            GroupId = product?.GroupId,
            GroupName = product?.Group?.Name
        };

        if (includeBom)
        {
            var bomSpec = new BillOfMaterialSpecification(product.Id);
            var boms = await _unitOfWork.Repository<BillOfMaterial>().ListAsync(bomSpec, cancellationToken);

            response.BillOfMaterials = boms.Select(x => new BillOfMaterialResponse
            {
                Id = x.Id,
                ItemId = x.ItemId,
                ItemName = x.Item?.Name,
                UnitId = x.UnitId,
                UnitName = x.Unit?.Name,
                Quantity = x.Quantity,
                LossPercentage = x.LossPercentage,
                Notes = x.Notes
            }).ToList();
        }

        if (includeSequence)
        {
            var seqSpec = new ProductionOperationTemplateSpecification(product.Id);
            var seqs = await _unitOfWork.Repository<ProductionOperationTemplate>().ListAsync(seqSpec, cancellationToken);

            response.Operations = seqs.Select(x => new ProductionOperationResponse
            {
                Id = x.Id,
                OperationName = x.OperationName,
                Sequence = x.Sequence,
                ExpectedHours = x.ExpectedHours
            }).ToList();
        }

        return response;
    }
}
