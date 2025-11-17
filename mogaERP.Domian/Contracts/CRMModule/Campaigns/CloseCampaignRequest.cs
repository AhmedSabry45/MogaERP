using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Contracts.CRMModule.Campaigns;

public class CloseCampaignRequest
{
    public DateTime EndDate { get; set; } = DateTime.UtcNow;
}

