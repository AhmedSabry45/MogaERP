using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Entities;

public class Campaign : BaseEntity
{
    public int ClientCampaignId { get; set; }
    public ClientCampaign ClientCampaign { get; set; }
    public string Name { get; set; } = string.Empty;
    public CampaignType Type { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal DailyCost { get; set; }
    public decimal CampaignBudgetBeforeTax { get; set; }
    public decimal CampaignBudgetAfterTax { get; set; }
    public decimal SpentAmount { get; set; }
    public decimal PaidAmount { get; set; }
}
