using mogaERP.Domain.Contracts.CRMModule.Campaigns;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Interfaces.CRMModule;

public interface IContractService
{
    Task<ApiResponse<string>> CreateAsync(ClientCampaignRequest request, CancellationToken cancellationToken);
    Task<ApiResponse<IReadOnlyList<ClientCampaignResponse>>> GetAllAsync(SearchRequest request, CancellationToken cancellationToken);
    Task<ApiResponse<ClientCampaignResponse>> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<ApiResponse<string>> UpdateAsync(int id, ClientCampaignRequest request, CancellationToken cancellationToken);
    Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken);
    Task<ApiResponse<IReadOnlyList<CampaignResponse>>> GetCampaignsByContractIdAsync(int contractId, CancellationToken cancellationToken);
}

