using mogaERP.Domain.Contracts.Notifications;

namespace mogaERP.Domain.Interfaces.Notifications;
public interface INotificationService
{
    Task<ApiResponse<PagedResponse<NotificationResponse>>> GetUserNotificationsAsync(string userId, int page = 1, int pageSize = 10, CancellationToken cancellationToken = default);
    Task<ApiResponse<NotificationResponse>> CreateNotificationAsync(string userId, string text, string type, string url = null, CancellationToken cancellationToken = default);
    Task<ApiResponse<string>> MarkAsReadAsync(int notificationId, CancellationToken cancellationToken = default);
    Task<ApiResponse<string>> MarkAllAsReadAsync(string userId, CancellationToken cancellationToken = default);
    Task<ApiResponse<int>> GetUnreadCountAsync(string userId, CancellationToken cancellationToken = default);
}
