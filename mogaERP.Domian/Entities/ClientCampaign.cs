using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Entities;

public class ClientCampaign :  BaseEntity
{
    public int CustomerId { get; set; }
    public Customer Customer { get; set; }
    public DateTime? FirstContractDate { get; set; }
    public DateTime? ContractFrom { get; set; }
    public DateTime? ContractTo { get; set; }
    public decimal ManagementFees { get; set; } 
    public decimal AdsBudget { get; set; }
    public decimal ContractValue { get; set; }
    public decimal CampaignsTotalAfterTax { get; set; }
    public int? ResponsibleId { get; set; }
    public Staff? Responsible { get; set; }
    public List<string> SocialLinks { get; set; } = new();
    public ICollection<ContractAttachment> Attachments { get; set; } = new HashSet<ContractAttachment>();
    public ICollection<Campaign> Campaigns { get; set; } = new HashSet<Campaign>();

}
public class ContractAttachment : BaseEntity
{
    public int ClientCampaignId { get; set; }
    public ClientCampaign ClientCampaign { get; set; } = null!;

    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public long Size { get; set; }
    public string ContentType { get; set; } = string.Empty;
}