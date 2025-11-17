using mogaERP.Domain.Contracts.ManufacturingModule;

namespace mogaERP.Domain.Interfaces.ManufacturingModule;

public interface IProductService
{
    // ======================== Product ========================
    Task<ApiResponse<ProductResponse>> CreateAsync(ProductRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<string>> UpdateAsync(int id, ProductRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<ApiResponse<ProductResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ApiResponse<PagedResponse<ProductResponse>>> GetAllAsync(SearchRequest request, CancellationToken cancellationToken = default);

    // ======================== Bill of Materials ========================
    Task<ApiResponse<List<BillOfMaterialResponse>>> GetBillOfMaterialsByProductIdAsync(int productId, CancellationToken cancellationToken = default);
    Task<ApiResponse<string>> UpdateBillOfMaterialsAsync(int productId, List<BillOfMaterialRequest> request, CancellationToken cancellationToken = default);
}
