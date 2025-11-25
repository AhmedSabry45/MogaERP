using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Contracts.Dashboard
{
    public class ReceivablePayableItem
    {
        public string AccountNumber { get; set; } = string.Empty;
        public string AccountName { get; set; } = string.Empty;
        public decimal Balance { get; set; }
    }

    public class ReceivablePayableResponse
    {
        public List<ReceivablePayableItem> Items { get; set; } = new List<ReceivablePayableItem>();
        public decimal TotalReceivable { get; set; } // الذمم المدينة
        public decimal TotalPayable { get; set; }    // الذمم الدائنة
    }

}
