namespace mogaERP.Domain.Contracts.AccountingModule.AdditionNotice;
public class AdditionNotificationRequest
{
    public DateTime? Date { get; set; }
    public int BankId { get; set; }
    public int AccountId { get; set; }
    public string CheckNumber { get; set; }
    public decimal Amount { get; set; }
    public string? Notes { get; set; }
}
