namespace mogaERP.Domain.Contracts.InventoryModule.DisbursementRequest;
public class DisbursementToReturnResponse
{
    public int Id { get; set; }
    public string Number { get; set; }
    public int? TargetId { get; set; }
    public string? TargetName { get; set; }
    public List<string> ItemsNames { get; set; } = [];
}
