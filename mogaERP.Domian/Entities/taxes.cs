namespace mogaERP.Domain.Entities;

public class Tax : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public decimal Percentage { get; set; }

    public AccountTree Account { get; set; }
    public int AccountId { get; set; }
}
