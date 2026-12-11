using Dapper;
using KitchenLib.Interfaces.Repositories;
using KitchenLib.Interfaces.Services;
using KitchenLib.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace KitchenLib.Services
{
    /// <summary>Provides password authentication and user registration.</summary>
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        /// <summary>Initializes the user service.</summary>
        /// <param name="userRepository">The user repository.</param>
        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        /// <summary>Authenticates a user using a username and password.</summary>
        /// <param name="username">The username.</param>
        /// <param name="password">The password.</param>
        /// <returns>The user, or <see langword="null"/> when credentials are invalid.</returns>
        public async Task<User?> AuthenticateAsync(string username, string password)
        {
            var user = await _userRepository.GetByUsernameAsync(username);

            if (user == null)
                return null;

            bool passwordIsValid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);

            if (!passwordIsValid)
                return null;

            return user;

        }
        /// <summary>Registers a user and hashes the password.</summary>
        /// <param name="username">The username.</param>
        /// <param name="password">The password.</param>
        /// <param name="email">The optional email address.</param>
        /// <returns>The registered user.</returns>
        public async Task<User> RegisterAsync(string username, string password, string? email = null)
        {
            var existingUser = await _userRepository.GetByUsernameAsync(username);

            if (existingUser != null)
                throw new InvalidOperationException("Username already exists.");

            if (!string.IsNullOrWhiteSpace(email))
            {
                existingUser = await _userRepository.GetByEmailAsync(email);
                if (existingUser != null)
                    throw new InvalidOperationException("Email already exists.");
            }

            string passwordHash = BCrypt.Net.BCrypt.HashPassword(password);

            var user = new User
            {
                Username = username,
                Email = email ?? string.Empty,
                PasswordHash = passwordHash
            };

            return await _userRepository.AddAsync(user);
        }

        /// <summary>Deletes a user by identifier.</summary>
        /// <param name="id">The user identifier.</param>
        /// <returns><see langword="true"/> when a user was deleted.</returns>
        public async Task<bool> DeleteAsync(int id)
        {
            return await _userRepository.DeleteAsync(id);
        }
    }
}
