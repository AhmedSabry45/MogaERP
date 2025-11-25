using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Contracts.Dashboard
{
    public class RevenueDetailsResponse
    {
        public List<RevenueAccountDetail> Accounts { get; set; } = new();
        public decimal TotalRevenue { get; set; }
    }

    public class RevenueAccountDetail
    {
        public string AccountNumber { get; set; } = "";
        public string AccountName { get; set; } = "";
        public decimal Total { get; set; }
    }

}
