using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Entities
{
    public class Accounts : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public int? LeadId { get; set; }
        public Leads? Lead { get; set; }
        public string? Email { get; set; }
        public string? CompanyName { get; set; }
        public string? PhoneNumber { get; set; }
        public string Country { get; set; }
        public string? Industry { get; set; }
        public ICollection<ActivityBase> Activities { get; set; }
    }
}
