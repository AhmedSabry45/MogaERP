using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Contracts.CRMModule.Campaigns;

public class UpdateCampaignSpendRequest
{
    public decimal AdditionalSpent { get; set; } // المبلغ اللي اتصرف دلوقتي يزيد
    public decimal? AdditionalPaid { get; set; } // لو دفع مبلغ
    public DateTime? AsOfDate { get; set; }
}
