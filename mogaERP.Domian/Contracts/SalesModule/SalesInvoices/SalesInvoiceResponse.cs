using mogaERP.Domain.Contracts.SalesModule.Customer;

namespace mogaERP.Domain.Contracts.SalesModule.SalesInvoices
{
    public class SalesInvoiceResponse
    {
        public int Id { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public DateTime InvoiceDate { get; set; }

        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public CustomerResponse CustomerData { get; set; } = new();

        public int? QuotationId { get; set; }
        public string? QuotationNumber { get; set; }

        public int RevenueTypeId { get; set; }
        public string RevenueTypeName { get; set; } = string.Empty;
        public int StoreId { get; set; }
        public int? TaxId { get; set; }
        public string? TaxName { get; set; }
        public decimal? TaxPercentage { get; set; }

        public bool IsTaxIncluded { get; set; }
        public string? Description { get; set; }
        public bool IsDeleted { get; set; }

        public List<SalesInvoiceItemResponse> Items { get; set; } = [];

        public decimal Discount { get; set; }

        public decimal Total { get; set; }

        public decimal Subtotal { get; set; }

        public decimal TotalWithholdingTax { get; set; }

        public decimal TaxAmount { get; set; }
        public decimal TotalWithTax { get; set; }

        public string Status { get; set; } = "Pending";

        public decimal PaidAmount { get; set; }
        public decimal RemainingAmount { get; set; }

        public List<SalesInvoicePaymentResponse> Payments { get; set; } = [];

        public int? DailyRestrictionId { get; set; }
        public string? DailyRestrictionNumber { get; set; }
        public int? MaterialIssuePermissionId { get; set; }
        public string? MaterialIssuePermissionNumber { get; set; }
        // New
        public bool  HasReturns { get; set; }
        public int? ReturnId { get; set; }
        public string? ReturnNumber { get; set; }
    }


    public class SalesInvoiceItemResponse
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;

        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public int StoreId { get; set; }

        public int? WithholdingTaxId { get; set; }
        public string? WithholdingTaxName { get; set; }
        public decimal? WithholdingTaxPercentage { get; set; }

        public decimal ItemWithholdingTaxAmount { get; set; }

        public decimal LineTotal { get; set; }
    }


    public class SalesInvoicePaymentResponse
    {
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string Method { get; set; } = string.Empty;
        public string DocumentNumber {  get; set; }
    }
}
