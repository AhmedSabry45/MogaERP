using mogaERP.Domain.Contracts.AccountingModule.AccountingGuidance;

namespace mogaERP.Domain.Interfaces.AccountingModule;
public interface IAccountingGuidanceService
{
    Task<ApiResponse<string>> CreateAsync(AccountingGuidanceRequest request, CancellationToken cancellationToken);
    Task<ApiResponse<IReadOnlyList<AccountingGuidanceResponse>>> GetAllAsync(SearchRequest searchRequest, CancellationToken cancellationToken);
    Task<ApiResponse<AccountingGuidanceResponse>> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<ApiResponse<string>> UpdateAsync(int id, AccountingGuidanceRequest request, CancellationToken cancellationToken);
    Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken);
}
