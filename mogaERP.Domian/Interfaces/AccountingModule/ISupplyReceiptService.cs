using mogaERP.Domain.Contracts.AccountingModule.DailyRestriction;
using mogaERP.Domain.Contracts.AccountingModule.SupplyReceipt;

namespace mogaERP.Domain.Interfaces.AccountingModule;
public interface ISupplyReceiptService
{
    Task<ApiResponse<PartialDailyRestrictionResponse>> CreateSupplyReceiptAsync(SupplyReceiptRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<SupplyReceiptResponse>> GetSupplyReceiptByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ApiResponse<string>> UpdateSupplyReceiptAsync(int id, SupplyReceiptRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<string>> DeleteSupplyReceiptAsync(int id, CancellationToken cancellationToken = default);
    Task<ApiResponse<PagedResponse<SupplyReceiptResponse>>> GetAllAsync(SearchRequest searchRequest, CancellationToken cancellationToken = default);
}