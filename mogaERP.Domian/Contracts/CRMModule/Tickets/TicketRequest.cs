using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Contracts.CRMModule.Tickets
{
    public class TicketRequest
    {
        public string Subject { get; set; }
        public string Description { get; set; }
        public int? AccountId { get; set; }
        public int? ContactId { get; set; }
        public int Priority { get; set; }
    }

}
