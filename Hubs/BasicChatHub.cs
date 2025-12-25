using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using SignalRTraining.Data;

namespace SignalRTraining.Hubs
{

    public class BasicChatHub : Hub
    {
        private readonly AppDbContext _db;

        public BasicChatHub(AppDbContext db)
        {
            _db = db;
        }

        public async Task SendMessageToAll(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return;

            var senderName = Context.User?.Identity?.Name ?? "Anonymous";

            await Clients.All.SendAsync("MessageReceived", senderName, message);
        }

        public async Task SendMessageToReceiver(string receiverEmail, string message)
        {
            if (string.IsNullOrWhiteSpace(message) || string.IsNullOrWhiteSpace(receiverEmail))
                return;

            var receiverUser = await _db.Users.AsNoTracking() 
                .FirstOrDefaultAsync(u => u.Email == receiverEmail);

            if (receiverUser == null)
            {
                await Clients.Caller.SendAsync("ErrorMessage", "User not found");
                return;
            }

            var senderName = Context.User?.Identity?.Name ?? "Anonymous";

            await Clients.User(receiverUser.Id)
                .SendAsync("MessageReceived", senderName, message);

            await Clients.Caller
                .SendAsync("MessageSent", receiverEmail, message);
        }
    }

}
