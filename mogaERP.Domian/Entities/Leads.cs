using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Entities
{
    public class Leads : BaseEntity
    {
        public LeadStatus LeadStatus  { get; set; }
        public string? BusinessDomain { get; set; }
        public string? NationalId { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? CompanyName { get; set; }
        public int? OwnerId { get; set; }
        public string Source { get; set; } // From Facebook , Google, LinkedIn, Instagram, Twitter, TikTok, YouTube, Website , etc
        public string LegalName { get; set; } = string.Empty;
        public string LegalNameAr { get; set; } = string.Empty;
        public string? AddressLine { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public bool IsConverted { get; set; } = false;

        public ICollection<ActivityBase> Activities { get; set; }
        public ICollection<Accounts> Accounts { get; set; }

    }
}
