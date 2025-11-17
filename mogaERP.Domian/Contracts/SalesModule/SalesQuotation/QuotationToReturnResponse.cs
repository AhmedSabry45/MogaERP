using mogaERP.Domain.Contracts.SalesModule.Customer;

namespace mogaERP.Domain.Contracts.SalesModule.SalesQuotation
{
    public class QuotationToReturnResponse
    {
        public string QuotationNumber { get; set; } = string.Empty;
        public DateTime QuotationDate { get; set; }
        public int? CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public string? Description { get; set; }
        public string ValidityPeriod { get; set; } = string.Empty;
        public DateTime? ValidUntil { get; set; }
        public bool IsTaxIncluded { get; set; }
        public List<SalesQuotationItemResponse> Items { get; set; } = new();
        public List<QPaymentTermResponse> PaymentTerms { get; set; } = new();

        public decimal Subtotal { get; set; }
        public int? TaxId { get; set; }
        public string? TaxName { get; set; }
        public decimal TaxPercentage { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalWithTax { get; set; }
        public CustomerResponse CustomerData { get; set; } = new();
    }
    public class QuotationItemResponse
    {
        public int ItemId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }

    }
    public class QPaymentTermResponse
    {
        public string Condition { get; set; } = string.Empty;
        public decimal Percentage { get; set; }
    }


}
