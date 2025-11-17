using Microsoft.AspNetCore.SignalR;

namespace mogaERP.Services.Hubs;
public class NotificationsHub : Hub<INotificationClient>
{
    public override Task OnConnectedAsync()
    {
        return base.OnConnectedAsync();
    }
}
