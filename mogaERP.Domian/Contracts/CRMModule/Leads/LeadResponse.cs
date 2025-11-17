using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Contracts.CRMModule.Leads
{
    public class LeadResponse
    {
        public int Id { get; set; }
        public string LegalName { get; set; } = string.Empty;
        public string? CompanyName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public string Source { get; set; } = string.Empty;
        public LeadStatus LeadStatus { get; set; }
        public bool IsDeleted { get; set; }
    }
}
