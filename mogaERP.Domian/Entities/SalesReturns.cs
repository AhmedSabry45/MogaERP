using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Entities
{
    public class SalesReturns : BaseEntity
    {
        public string ReturnNumber { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public int? CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public int? InvoiceId { get; set; }
        public Invoice? Invoice { get; set; }
        public decimal TotalAmount { get; set; }
        public string? Description { get; set; }
        public int? DailyRestrictionId { get; set; }
        public DailyRestriction? DailyRestriction { get; set; }
        public int? ReceiptPermissionId { get; set; }
        public ReceiptPermission? ReceiptPermission { get; set; }
        public ICollection<ReturnItem> Items { get; set; } = new List<ReturnItem>();
    }
    public class ReturnItem : BaseEntity
    {
        public int ReturnId { get; set; }
        public SalesReturns? Return { get; set; }
        public int ItemId { get; set; }
        public Item? Item { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; } 
        public decimal TaxAmount { get; set; }
        public decimal WithholdingTaxAmount { get; set; }
        public int? WithholdingTaxId { get; set; }
        public Tax? WithholdingTax { get; set; }
        public decimal TotalWithTax { get; set; }
        public decimal TaxPercentage { get; set; }
        public decimal WithholdingTaxPercentage { get; set; }
    }
}
