using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Services.Specifications;
public class ClientCampaignSpecification : BaseSpecification<ClientCampaign>
{
    public ClientCampaignSpecification(SearchRequest request, bool asNoTracking = true)
        : base(x => !x.IsDeleted)
    {
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var t = request.SearchTerm.Trim();
            AddCriteria(x =>
                x.Customer.Name.Contains(t) ||
                x.ResponsibleId.ToString().Contains(t)
            );
        }

        AddInclude(x => x.Customer);
        AddInclude(x => x.Responsible);
        AddInclude(x => x.Campaigns);
        ApplyOrderByDescending(x => x.Id);
        if (asNoTracking) ApplyAsNoTracking();
    }

    public ClientCampaignSpecification(int id)
        : base(x => x.Id == id && !x.IsDeleted)
    {
        AddInclude(x => x.Customer);
        AddInclude(x => x.Responsible);
        AddInclude(x => x.Campaigns);
    }
}