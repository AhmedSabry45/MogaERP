using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Entities
{
    public class CallLogs : BaseEntity
    {
        public int LeadId { get; set; }
        public Leads? Lead { get; set; }
        public int? AccountId { get; set; }
        public Accounts? Account { get; set; }
        public string? AgentId { get; set; }
        public ApplicationUser? Agent { get; set; }
        public CallType CallType { get; set; }
        public DateTime CallStartTime { get; set; }
        public DateTime CallEndTime { get; set; }
        public string CallStatus { get; set; }= string.Empty; // Completed, Missed, etc.
        public int DurationInSeconds { get; set; }
        public string? Notes { get; set; }
    }
}
