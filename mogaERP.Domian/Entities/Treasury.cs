namespace mogaERP.Domain.Entities;
public class Treasury : BaseEntity
{
    public int AccountId { get; set; }
    public AccountTree Account { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? Currency { get; set; }
    public decimal OpeningBalance { get; set; }
    public decimal CurrentBalance { get; set; }
    public int? BranchId { get; set; }
    public Branch? Branch { get; set; } = default!;
}
