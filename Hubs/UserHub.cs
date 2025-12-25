using Microsoft.AspNetCore.SignalR;

namespace SignalRTraining.Hubs
{
    public class UserHub : Hub
    {
        private static readonly object _lock = new();

        private static int TotalUsers = 0;
        private static int TotalViews = 0;

        public override async Task OnConnectedAsync()
        {
            int users;
            lock (_lock)
            {
                TotalUsers++;
                users = TotalUsers;
            }

            await Clients.All.SendAsync("updateUsers", users);
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            int users;
            lock (_lock)
            {
                TotalUsers--;
                users = TotalUsers;
            }

            await Clients.All.SendAsync("updateUsers", users);
            await base.OnDisconnectedAsync(exception);
        }

        public async Task OnWindowLoaded()
        {
            int views;
            lock (_lock)
            {
                TotalViews++;
                views = TotalViews;
            }

            await Clients.All.SendAsync("updatedView", views);
        }
    }
}
