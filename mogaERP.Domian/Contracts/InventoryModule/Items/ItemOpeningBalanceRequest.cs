namespace mogaERP.Domain.Contracts.InventoryModule.Items;
public class ItemOpeningBalanceRequest
{
    public long OpeningBalance { get; set; }
    public DateTime? ProductionDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
}
