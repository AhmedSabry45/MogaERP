using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Contracts.CRMModule.Opportunities
{
    public class OpportunityResponse
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Stage { get; set; }
        public string Status { get; set; }
        public decimal EstimatedValue { get; set; }
    }

}
