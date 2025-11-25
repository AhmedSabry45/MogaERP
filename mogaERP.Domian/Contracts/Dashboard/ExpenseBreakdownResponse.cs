using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Contracts.Dashboard
{
    public class ExpenseBreakdownResponse
    {
        public List<string> Categories { get; set; } = new();
        public List<decimal> Values { get; set; } = new();
    }

    public class ExpenseBreakdownItem
    {
        public string AccountName { get; set; } = "";
        public decimal Value { get; set; }
    }

}
