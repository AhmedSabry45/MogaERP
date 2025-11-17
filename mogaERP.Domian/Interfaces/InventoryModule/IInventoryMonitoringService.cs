namespace mogaERP.Domain.Interfaces.InventoryModule;
public interface IInventoryMonitoringService
{
    // check stock and expiryDate for an item.
    Task CheckItemStockAsync(int itemId, CancellationToken cancellationToken = default);
    Task CheckAllItemsExpiryAsync(CancellationToken cancellationToken = default);
}
