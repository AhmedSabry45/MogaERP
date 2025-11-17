using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Entities
{
    public class Opportunities : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }

        public int? LeadId { get; set; }
        public Leads? Lead { get; set; }

        public int? AccountId { get; set; }
        public Accounts? Account { get; set; }

        public decimal EstimatedValue { get; set; }
        public DateTime? ExpectedCloseDate { get; set; }

        public OpportunityStage Stage { get; set; } = OpportunityStage.Lead;
        public OpportunityStatus Status { get; set; } = OpportunityStatus.Open;
    }
}
