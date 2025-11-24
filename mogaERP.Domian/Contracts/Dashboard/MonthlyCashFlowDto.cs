using System;
using System.Collections.Generic;

namespace mogaERP.Domain.Contracts.Dashboard
{
    public class MonthlyCashFlowDto
    {
        public List<string> Months { get; set; } = new List<string>();       
        public List<decimal> Incomes { get; set; } = new List<decimal>();    
        public List<decimal> Expenses { get; set; } = new List<decimal>(); 
    }
}
