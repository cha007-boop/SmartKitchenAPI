using KitchenLib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace KitchenLib.Interfaces.Repositories
{
    /// <summary>Provides persistence operations for users.</summary>
    public interface IUserRepository
    {
        /// <summary>Gets a user by identifier.</summary>
        /// <param name="id">The user identifier.</param>
        /// <returns>The user, or <see langword="null"/> when not found.</returns>
        Task<User?> GetByIdAsync(int id);

        /// <summary>Gets a user by username.</summary>
        /// <param name="username">The username.</param>
        /// <returns>The user, or <see langword="null"/> when not found.</returns>
        Task<User?> GetByUsernameAsync(string username);

        /// <summary>Gets a user by email address.</summary>
        /// <param name="username">The email address.</param>
        /// <returns>The user, or <see langword="null"/> when not found.</returns>
        Task<User?> GetByEmailAsync(string username);

        /// <summary>Adds a user.</summary>
        /// <param name="user">The user to add.</param>
        /// <returns>The persisted user.</returns>
        Task<User> AddAsync(User user);

        /// <summary>Deletes a user by identifier.</summary>
        /// <param name="id">The user identifier.</param>
        /// <returns><see langword="true"/> when a user was deleted.</returns>
        Task<bool> DeleteAsync(int id);
    }
}
