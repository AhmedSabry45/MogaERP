namespace mogaERP.Domain.Contracts.AccountingModule.Treasury;
public class TreasuryRequest
{
    public int AccountId { get; set; }
    public string Name { get; set; }
    public string? Currency { get; set; }
    public decimal OpeningBalance { get; set; } = 0m;
}
