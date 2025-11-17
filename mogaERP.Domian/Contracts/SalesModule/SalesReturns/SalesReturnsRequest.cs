using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Contracts.SalesModule.SalesReturns
{
    public class SalesReturnRequest
    {
        public DateTime ReturnDate { get; set; }
        public int CustomerId { get; set; }
        public int InvoiceId { get; set; }

        public string? Description { get; set; }

        public List<SalesReturnItemRequest> Items { get; set; } = [];
    }

    public class SalesReturnItemRequest
    {
        public int ItemId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public int? WithholdingTaxId { get; set; }
        public decimal WithholdingTaxPercentage { get; set; }
        public decimal TaxPercentage { get; set; }
    }
}
