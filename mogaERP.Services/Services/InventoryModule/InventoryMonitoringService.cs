using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using mogaERP.Domain.Common;
using mogaERP.Domain.Interfaces.InventoryModule;
using mogaERP.Domain.Interfaces.Notifications;

namespace mogaERP.Services.Services.InventoryModule;
public class InventoryMonitoringService(
    IUnitOfWork unitOfWork,
    INotificationService notificationService,
    UserManager<ApplicationUser> userManager,
    ILogger<InventoryMonitoringService> logger) : IInventoryMonitoringService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly INotificationService _notificationService = notificationService;
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly ILogger<InventoryMonitoringService> _logger = logger;

    public async Task CheckAllItemsExpiryAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var warningDays = 30; // عدد الأيام اللي قبل الانتهاء نبدأ نحذر فيها

            var batches = await _unitOfWork.Repository<ItemBatch>()
                .Query(x =>
                    x.ExpiryDate != null &&
                    !x.IsDeleted &&
                    x.RemainingQuantity > 0 &&
                    x.Item.HasExpiryDate)
                .Include(x => x.Item)
                .ToListAsync(cancellationToken);

            if (!batches.Any())
            {
                _logger.LogInformation("No batches with expiry dates found for checking.");
                return;
            }

            var recipients = await GetNotificationRecipientsAsync();

            if (recipients.Count == 0)
            {
                _logger.LogWarning("No recipients found for expiry notifications.");
                return;
            }

            foreach (var batch in batches)
            {
                if (!batch.ExpiryDate.HasValue) continue;

                double? daysLeft = batch.ExpiryDate.HasValue
                    ? (batch.ExpiryDate.Value - DateTime.UtcNow).TotalDays
                    : null;

                if (daysLeft > warningDays) continue;

                string message;
                string notificationType;

                if (daysLeft <= 0)
                {
                    message = $"الصنف '{batch.Item.Name}' في الدفعة رقم '{batch.BatchNumber}' انتهت صلاحيته في {batch.ExpiryDate:dd/MM/yyyy}.";
                    notificationType = "Inventory.ItemBatchExpired";
                }
                else
                {
                    message = $"الصنف '{batch.Item.Name}' في الدفعة رقم '{batch.BatchNumber}' سينتهي خلال {daysLeft:N0} يوم (تاريخ الانتهاء: {batch.ExpiryDate:dd/MM/yyyy}).";
                    notificationType = "Inventory.ItemBatchNearExpiry";
                }

                var url = $"/items/{batch.ItemId}";
                var tasks = recipients.Select(userId =>
                    _notificationService.CreateNotificationAsync(
                        userId,
                        message,
                        notificationType,
                        url,
                        cancellationToken));

                await Task.WhenAll(tasks);
                _logger.LogInformation("Expiry alert sent for batch {BatchNumber} of item {ItemId}", batch.BatchNumber, batch.ItemId);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while checking expiry dates for item batches.");
        }
    }

    public async Task CheckItemStockAsync(int itemId, CancellationToken cancellationToken = default)
    {
        try
        {
            var item = await _unitOfWork.Repository<Item>()
                .Query(x => x.Id == itemId && !x.IsDeleted)
                .FirstOrDefaultAsync(cancellationToken);

            if (item == null)
            {
                _logger.LogWarning("Item with id {ItemId} not found while checking stock", itemId);
                return;
            }

            var orderLimit = item.OrderLimit;
            var warningThreshold = orderLimit + (orderLimit * 0.1); // 10% above reorder level

            if (item.CurrentBalance <= warningThreshold)
            {
                var message = item.CurrentBalance <= orderLimit
                    ? $"تنبيه: مخزون الصنف '{item.Name}' وصل إلى حد إعادة الطلب. الرصيد الحالي: {item.CurrentBalance}, حد إعادة الطلب: {orderLimit}"
                    : $"تنبيه: مخزون الصنف '{item.Name}' يقترب من حد إعادة الطلب. الرصيد الحالي: {item.CurrentBalance}, حد إعادة الطلب: {orderLimit}";

                var url = $"/items/{item.Id}";
                var notificationType = item.CurrentBalance <= orderLimit
                    ? "Inventory.ReorderLevelReached"
                    : "Inventory.ApproachingReorderLevel";

                var recipients = await GetNotificationRecipientsAsync();

                if (recipients.Count == 0)
                {
                    _logger.LogWarning("No recipients found for stock alert. ItemId: {ItemId}", itemId);
                    return;
                }

                // Send notifications concurrently
                var notificationTasks = recipients.Select(async userId =>
                {
                    try
                    {
                        var result = await _notificationService.CreateNotificationAsync(
                            userId,
                            message,
                            notificationType,
                            url,
                            cancellationToken
                        );

                        if (!result.IsSuccess)
                        {
                            _logger.LogWarning(
                                "Failed to send stock notification to user {UserId} for item {ItemId}. Error: {Error}",
                                userId, itemId, result.Message);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex,
                            "Error sending stock notification to user {UserId} for item {ItemId}",
                            userId, itemId);
                    }
                });

                await Task.WhenAll(notificationTasks);

                _logger.LogInformation(
                    "Stock alert sent for item {ItemId}. Current Balance: {CurrentBalance}, Reorder Level: {ReorderLevel}",
                    itemId, item.CurrentBalance, orderLimit);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking stock for item {ItemId}", itemId);
        }
    }

    private async Task<HashSet<string>> GetNotificationRecipientsAsync()
    {
        var recipients = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        try
        {
            var systemAdmins = await _userManager.GetUsersInRoleAsync(DefaultRoles.SystemAdmin.Name);
            var storeKeepers = await _userManager.GetUsersInRoleAsync(DefaultRoles.StoreKeeper.Name);

            foreach (var user in systemAdmins.Concat(storeKeepers))
            {
                if (!string.IsNullOrWhiteSpace(user.Id))
                    recipients.Add(user.Id);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error fetching notification recipients");
        }

        return recipients;
    }
}
