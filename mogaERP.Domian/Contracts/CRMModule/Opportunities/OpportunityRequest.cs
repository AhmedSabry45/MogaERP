using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Contracts.CRMModule.Opportunities
{
    public class OpportunityRequest
    {
        public string Title { get; set; }
        public string? Description { get; set; }
        public int? LeadId { get; set; }
        public int? AccountId { get; set; }
        public decimal EstimatedValue { get; set; }
        public DateTime? ExpectedCloseDate { get; set; }
    }

}
