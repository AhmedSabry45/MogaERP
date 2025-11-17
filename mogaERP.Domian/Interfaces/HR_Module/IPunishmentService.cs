using mogaERP.Domain.Common;
using mogaERP.Domain.Contracts.HR.Punishment;

namespace mogaERP.Domain.Interfaces.HR_Module;

public interface IPunishmentService
{
    Task<ApiResponse<string>> CreateAsync(PunishmentRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<string>> UpdateAsync(int id, PunishmentRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<ApiResponse<PunishmentResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ApiResponse<IEnumerable<PunishmentResponse>>> GetAllAsync(SearchRequest request, CancellationToken cancellationToken = default);
}
