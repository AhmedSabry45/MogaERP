using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Contracts.CRMModule.Campaigns;

public class CampaignRequest
{
    public int ClientCampaignId { get; set; } 
    public string Name { get; set; } = string.Empty;
    public string CampaignNumber { get; set; } = string.Empty;
    public CampaignType Type { get; set; }
    public decimal DailyCost { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal CampaignBudgetBeforeTax { get; set; }
}
