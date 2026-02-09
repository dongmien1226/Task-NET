using Microsoft.AspNetCore.SignalR;

namespace ClothingStoreBackend.Hubs
{
    public class CustomUserIdProvider : IUserIdProvider
    {
        public string? GetUserId(HubConnectionContext connection)
        {
            // This maps the SignalR connection to the logged-in user's email or name
            return connection.User?.Identity?.Name;
        }
    }
}