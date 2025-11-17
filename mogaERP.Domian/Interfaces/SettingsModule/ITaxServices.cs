using mogaERP.Domain.Contracts.SettingsModule;

namespace mogaERP.Domain.Interfaces.SettingsModule
{
    public interface ITaxServices
    {
        Task<ApiResponse<TaxesResponse>> CreateAsync(TaxRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> UpdateAsync(int id, TaxRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken);
        Task<ApiResponse<PagedResponse<TaxesResponse>>> GetAllAsync(SearchRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<TaxesResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    }
}
