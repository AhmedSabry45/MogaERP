using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Contracts.CRMModule.Campaigns;

public class ClientCampaignResponse
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime? FirstContractDate { get; set; }
    public DateTime? ContractFrom { get; set; }
    public DateTime? ContractTo { get; set; }
    public decimal ContractValue { get; set; }
    public decimal CampaignsTotalAfterTax { get; set; }
    public int? ResponsibleId { get; set; }
    public string? ResponsibleName { get; set; }
    public List<string> SocialLinks { get; set; } = new();
    public List<string> Attachments { get; set; } = new();
}
