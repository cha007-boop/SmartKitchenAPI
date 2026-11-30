using SmartKitchenAPI.Models;

namespace SmartKitchenAPI
{
    public interface IAuthenticator
    {
        Task<User?> Authenticate(string username, string password);
    }
}
