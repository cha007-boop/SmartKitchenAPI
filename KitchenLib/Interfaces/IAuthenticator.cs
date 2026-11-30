using KitchenLib.Models;

namespace SmartKitchenAPI
{
    public interface IAuthenticator
    {
        Task<User?> AuthenticateAsync(string username, string password);
    }
}
