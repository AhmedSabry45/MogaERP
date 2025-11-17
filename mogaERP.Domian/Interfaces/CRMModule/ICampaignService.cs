using mogaERP.Domain.Contracts.CRMModule.Campaigns;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Interfaces.CRMModule;

public interface ICampaignService
{
    Task<ApiResponse<string>> CreateAsync(CampaignRequest request, CancellationToken cancellationToken);
    Task<ApiResponse<string>> UpdateAsync(int id, CampaignRequest request, CancellationToken cancellationToken);
    Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken);
    Task<ApiResponse<string>> UpdateSpendAsync(int id, UpdateCampaignSpendRequest request, CancellationToken cancellationToken);
    Task<ApiResponse<string>> CloseCampaignAsync(int id, CloseCampaignRequest request, CancellationToken cancellationToken);
}

