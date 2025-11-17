using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Contracts.SettingsModule
{
    public class TaxesResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Percentage { get; set; }
        public int AccountId { get; set; }
        public string AccountName { get; set; } = string.Empty;
    }
}
