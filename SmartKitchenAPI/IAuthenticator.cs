using SmartKitchenAPI.Models;

namespace SmartKitchenAPI
{
    public interface IAuthenticator
    {
        User? Authenticate(string username, string password);
    }
}
