using mogaERP.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Services.Specifications;

public class CampaignSpecification : BaseSpecification<Campaign>
{
    public CampaignSpecification(int clientCampaignId, bool asNoTracking = true)
        : base(x => x.ClientCampaignId == clientCampaignId && !x.IsDeleted)
    {
        AddInclude(x => x.ClientCampaign);
        if (asNoTracking) ApplyAsNoTracking();
    }

    public CampaignSpecification(int clientCampaignId, int campaignId)
        : base(x => x.ClientCampaignId == clientCampaignId && x.Id == campaignId && !x.IsDeleted)
    {
        AddInclude(x => x.ClientCampaignId);
    }
}
