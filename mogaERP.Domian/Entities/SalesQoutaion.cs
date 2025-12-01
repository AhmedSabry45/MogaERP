using System.ComponentModel.DataAnnotations.Schema;

namespace mogaERP.Domain.Entities
{
    public class SalesQuotation : BaseEntity
    {
        public string QuotationNumber { get; set; } = string.Empty;
        public DateTime Date { get; set; }

        public int? CustomerId { get; set; }
        public Customer? Customer { get; set; }

        public string? ValidityPeriod { get; set; }

        public List<PaymentTerm> PaymentTerms { get; set; } = new();

        public bool IsTaxIncluded { get; set; }

        public ICollection<QuotationItem> Items { get; set; } = [];

        public int? TaxId { get; set; }

        public Tax? Tax { get; set; }

        public string? Description { get; set; }

        public decimal Subtotal => Items?.Sum(i => i.Quantity * i.UnitPrice) ?? 0;

        public decimal TaxPercentage => Tax?.Percentage ?? 0;

        public decimal TaxAmount => IsTaxIncluded ? (Subtotal * (TaxPercentage / 100)) : 0;

        public decimal TotalWithTax => Subtotal + TaxAmount;

        public Invoice? Invoice { get; set; }

        public bool IsPaymentTermsValid()
        {
            var totalPercentage = PaymentTerms.Sum(p => p.Percentage);
            return totalPercentage == 100;
        }
    }

    public class QuotationItem : BaseEntity
    {
        public int QuotationId { get; set; }
        public SalesQuotation Quotation { get; set; } = null!;
        public int ItemId { get; set; }
        public Item? Item { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    public class PaymentTerm : BaseEntity
    {
        public int QuotationId { get; set; }
        public SalesQuotation Quotation { get; set; } = null!;
        public decimal Percentage { get; set; }
        public string Condition { get; set; } = string.Empty;
    }

    public class Invoice : BaseEntity
    {
        public string InvoiceNumber { get; set; } = string.Empty;
        public DateTime? Date { get; set; }
        public int? QuotationId { get; set; }
        public SalesQuotation? Quotation { get; set; }

        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }

        public ICollection<InvoiceItem> Items { get; set; } = new List<InvoiceItem>();

        public int RevenueTypeId { get; set; }
        public AccountTree? RevenueType { get; set; }

        public int? TaxId { get; set; }
        public Tax? Tax { get; set; }
        public int StoreId { get; set; }
        public bool IsTaxIncluded { get; set; }

        public decimal Discount { get; set; }
        public decimal Total { get; set; }
        public decimal Subtotal { get; set; }
        public decimal TotalWithholdingTax { get; set; }
        public decimal TaxPercentage { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalWithTax { get; set; } // الاجمالي النهائي

        public InvoiceStatus Status { get; set; } = InvoiceStatus.Pending;
        public bool HasReturns { get; set; }
        public int? ReturnId { get; set; }
        public SalesReturns? SalesReturns { get; set; }

        public ICollection<InvoicePayment> Payments { get; set; } = new List<InvoicePayment>();
        public decimal PaidAmount { get; set; }
        public decimal RemainingAmount { get; set; }

        public string? Description { get; set; }

        // new 
        public int? DailyRestrictionId { get; set; }
        public DailyRestriction? DailyRestriction { get; set; }
        public int? MaterialIssuePermissionId { get; set; }
        public MaterialIssuePermission? MaterialIssuePermission { get; set; }
    }

    public class InvoiceItem : BaseEntity
    {
        public int InvoiceId { get; set; }
        public Invoice? Invoice { get; set; }

        public int ItemId { get; set; }
        public Item? Item { get; set; }

        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public int? WithholdingTaxId { get; set; }
        public Tax? WithholdingTax { get; set; }

        public decimal LineTotal { get; set; }
        public decimal ItemWithholdingTaxAmount { get; set; }
    }


    [Table("SalesInvoicePayments", Schema = "Sales")]
    public class InvoicePayment : BaseEntity
    {
        public int InvoiceId { get; set; }
        public Invoice? Invoice { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public PaymentType PaymentType { get; set; }
        public string? DocumentNumber { get; set; }
    }
}
