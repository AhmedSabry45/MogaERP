using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Contracts.CRMModule.Campaigns;

public class ClientCampaignRequest
{
    public int CustomerId { get; set; }
    public DateTime FirstContractDate { get; set; }
    public DateTime ContractFrom { get; set; }
    public DateTime ContractTo { get; set; }

    public decimal ManagementFees { get; set; }
    public decimal AdsBudget { get; set; }
    public decimal ContractValue => ManagementFees + AdsBudget;

    public int? ResponsibleId { get; set; }
    public List<string>? SocialLinks { get; set; }
    public List<AttachmentRequest>? Attachments { get; set; }
}

public class AttachmentRequest
{
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public long Size { get; set; }
    public string ContentType { get; set; } = string.Empty;
}

