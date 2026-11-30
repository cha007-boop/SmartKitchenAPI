using KitchenLib.Models;

namespace KitchenLib.Interfaces.Services
{
    public interface IAuthenticator
    {
        Task<User?> AuthenticateAsync(string username, string password);
    }
}
