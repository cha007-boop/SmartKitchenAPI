using KitchenLib.Models;

namespace KitchenLib.Interfaces.Services
{
    public interface IUserService
    {
        Task<User?> AuthenticateAsync(string username, string password);
        Task<User> RegisterAsync(string username, string password, string? email = null);
    }
}
