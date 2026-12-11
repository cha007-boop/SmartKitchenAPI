using KitchenLib.Models;

namespace KitchenLib.Interfaces.Services
{
    /// <summary>Provides user authentication and registration operations.</summary>
    public interface IUserService
    {
        /// <summary>Authenticates a user.</summary>
        /// <param name="username">The username.</param>
        /// <param name="password">The plain-text password.</param>
        /// <returns>The authenticated user, or <see langword="null"/> when authentication fails.</returns>
        Task<User?> AuthenticateAsync(string username, string password);
        /// <summary>Registers a new user.</summary>
        /// <param name="username">The username.</param>
        /// <param name="password">The plain-text password.</param>
        /// <param name="email">The optional email address.</param>
        /// <returns>The registered user.</returns>
        Task<User> RegisterAsync(string username, string password, string? email = null);

        /// <summary>Deletes a user by identifier.</summary>
        /// <param name="id">The user identifier.</param>
        /// <returns><see langword="true"/> when a user was deleted.</returns>
        Task<bool> DeleteAsync(int id);
    }
}
