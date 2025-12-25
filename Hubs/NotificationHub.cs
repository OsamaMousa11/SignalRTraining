using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
namespace SignalRTraining.Hubs
{
    public class NotificationHub : Hub
    {
        private static readonly object _lock = new();
        private static readonly List<string> messages = new List<string>();

        public async Task SendMessage(string message)
        {
         
            if (string.IsNullOrWhiteSpace(message))
                return;

            lock (_lock)
            {
                messages.Add(message);
            }
            await LoadMessages();
        }

        public async Task LoadMessages()
        {
            List<string> messageList;
            int count;
            lock (_lock)
            {
                messageList = new List<string>(messages);
                count = messages.Count;
            }

            await Clients.All.SendAsync("LoadNotification", messageList, count);

        }
    }
}