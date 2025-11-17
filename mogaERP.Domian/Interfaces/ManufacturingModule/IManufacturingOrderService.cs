using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using mogaERP.Domain.Contracts.ManufacturingModule;

namespace mogaERP.Domain.Interfaces.ManufacturingModule
{
    public interface IManufacturingOrderService
    {
        Task<ApiResponse<ItemStoreBalanceResponse>> GetItemStoreBalanceAsync(int itemId, int storeId, CancellationToken cancellationToken = default);
        Task<ApiResponse<ManufacturingOrderResponse>> CreateAsync(ManufacturingOrderRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> UpdateAsync(int id, ManufacturingOrderRequest request, CancellationToken cancellationToken = default);
        //Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<ManufacturingOrderResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedResponse<ManufacturingOrderResponse>>> GetAllAsync(SearchRequest request, CancellationToken cancellationToken = default);
        //Task<ApiResponse<string>> StartProductionAsync(int orderId, CancellationToken cancellationToken = default);
        //Task<ApiResponse<string>> CompleteProductionAsync(int orderId, CancellationToken cancellationToken = default);
        //Task <ApiResponse<List<string>>> CompleteOperationAsync(int orderId , CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> UpdateStatusAsync(
            int orderId,
            ManufacturingOrderStatus newStatus,
            CancellationToken cancellationToken = default);
        Task<ApiResponse<ManufacturingOrderOperationResponse>> CompleteOperationAsync(
       int manufacturingOrderId,
       int operationId,
       CancellationToken cancellationToken = default);

        Task<ApiResponse<List<ManufacturingOrderProgressResponse>>> GetAllOrdersWithProgressAsync(
            CancellationToken cancellationToken = default);
    }
}
