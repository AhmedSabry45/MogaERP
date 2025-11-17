using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Entities
{
    public class Contacts : BaseEntity
    {
        public string FullName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Position { get; set; }
        public string? Department { get; set; }

        public int? AccountId { get; set; }
        public Accounts? Account { get; set; }

        public int? LeadId { get; set; }
        public Leads? Lead { get; set; }

        public ICollection<CallLogs> CallLogs { get; set; } = new List<CallLogs>();
        public ICollection<ActivityBase> Activites { get; set; } = new List<ActivityBase>();
    }
}
