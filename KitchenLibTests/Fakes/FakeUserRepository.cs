using KitchenLib.Interfaces.Repositories;
using KitchenLib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace KitchenLibTests.Fakes
{
    public class FakeUserRepository : IUserRepository
    {
        private readonly List<User> _users = new();
        private int _nextId = 1;

        public Task<User?> GetByIdAsync(int id)
        {
            User? user = _users.FirstOrDefault(u => u.Id == id);
            return Task.FromResult(user);
        }

        public Task<User?> GetByUsernameAsync(string username)
        {
            User? user = _users.FirstOrDefault(
                u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)
            );

            return Task.FromResult(user);
        }

        public Task<User> AddAsync(User user)
        {
            user.Id = _nextId++;

            _users.Add(user);

            return Task.FromResult(user);
        }

        public Task<bool> DeleteAsync(int id)
        {
            User? user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null)
            {
                return Task.FromResult(false);
            }

            _users.Remove(user);
            return Task.FromResult(true);
        }

        public Task<User?> GetByEmailAsync(string email)
        {
            User? user = _users.FirstOrDefault(
                u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)
            );

            return Task.FromResult(user);
        }
    }
}
