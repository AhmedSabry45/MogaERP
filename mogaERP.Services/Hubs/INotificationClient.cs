using mogaERP.Domain.Contracts.Notifications;

namespace mogaERP.Services.Hubs;
public interface INotificationClient
{
    Task ReceiveNotification(NotificationResponse notification);
    Task UnreadCountUpdated(int count);
}
