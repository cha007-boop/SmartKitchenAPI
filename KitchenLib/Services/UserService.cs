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
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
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
    }
}
