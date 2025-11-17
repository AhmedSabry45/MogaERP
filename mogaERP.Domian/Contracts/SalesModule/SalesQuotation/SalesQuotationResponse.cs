namespace mogaERP.Domain.Contracts.SalesModule.SalesQuotation
{
    public class SalesQuotationResponse
    {
        public int Id { get; set; }
        public string? QuotationNumber { get; set; }
        public DateTime QuotationDate { get; set; }

        public int? CustomerId { get; set; }
        public string? CustomerName { get; set; }

        public string? Description { get; set; }
        
        public DateTime? ValidUntil { get; set; }

        public bool IsTaxIncluded { get; set; }
        public bool IsDeleted { get; set; }
        public List<SalesQuotationItemResponse> Items { get; set; } = [];
        public List<PaymentTermResponse> PaymentTerms { get; set; } = [];

        public decimal Subtotal { get; set; }
        public int? TaxId { get; set; }
        public string? TaxName { get; set; }
        public decimal? TaxPercentage { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalWithTax { get; set; }
    }

    public class SalesQuotationItemResponse
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
    }

    public class PaymentTermResponse
    {
        public string Condition { get; set; } = string.Empty;
        public decimal Percentage { get; set; }
    }
}
