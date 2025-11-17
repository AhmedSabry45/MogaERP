using System;
using System.Collections.Generic;

namespace mogaERP.Domain.Contracts.SalesModule.SalesReturns
{
    public class SalesReturnResponse
    {
        public int Id { get; set; }
        public string ReturnNumber { get; set; } = string.Empty;
        public DateTime ReturnDate { get; set; }
        public int? CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public int? InvoiceId { get; set; }
        public string? InvoiceNumber { get; set; }
        public bool IsDeleted { get; set; }
        public decimal TotalBeforeTax { get; set; }
        public decimal TotalTaxAmount { get; set; }
        public decimal TotalWithholdingTaxAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public string? Description { get; set; }
        public List<SalesReturnItemResponse> Items { get; set; } = [];
    }
    public class SalesReturnItemResponse
    {
        public int ItemId { get; set; }

        public string ItemName { get; set; } = string.Empty;

        public decimal Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal TotalBeforeTax { get; set; }

        public decimal TaxAmount { get; set; }

        public decimal WithholdingTaxAmount { get; set; }

        public decimal TotalWithTax { get; set; }

        public decimal TaxPercentage { get; set; }

        public decimal WithholdingTaxPercentage { get; set; }
    }
}
