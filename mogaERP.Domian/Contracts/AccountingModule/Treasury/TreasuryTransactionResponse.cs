namespace mogaERP.Domain.Contracts.AccountingModule.Treasury;
public class TreasuryTransactionResponse
{
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public int TreasuryId { get; set; }
    public decimal PreviousBalance { get; set; }
    public decimal TotalCredits { get; set; }
    public decimal TotalDebits { get; set; }
    public decimal CurrentBalance { get; set; }
    public List<TransactionDetail> Transactions { get; set; } = new();
}
