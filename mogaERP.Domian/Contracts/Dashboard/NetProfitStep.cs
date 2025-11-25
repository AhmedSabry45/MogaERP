using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Contracts.Dashboard
{
    public class NetProfitStep
    {
        public string Name { get; set; } = string.Empty;
        public decimal Value { get; set; }
    }

    public class NetProfitDetailsResponse
    {
        public List<NetProfitStep> Steps { get; set; } = new();
        public decimal NetProfit { get; set; }
    }

}
