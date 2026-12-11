using KitchenLib.Interfaces.Repositories;
using KitchenLib.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Dapper;
using Microsoft.Data.SqlClient;

namespace KitchenLib.Repositories
{
    /// <summary>Stores users in SQL Server.</summary>
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;
        /// <summary>Initializes the repository.</summary>
        /// <param name="connectionString">The SQL Server connection string.</param>
        public UserRepository(string connectionString)
        {
            _connectionString = connectionString;
        }
        /// <summary>Adds a user.</summary>
        /// <param name="user">The user to persist.</param>
        /// <returns>The persisted user.</returns>
        public async Task<User> AddAsync(User user)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = """
                    INSERT INTO Users (Username, Email, PasswordHash)
                    OUTPUT INSERTED.Id
                    VALUES (@Username, @Email, @PasswordHash)
                    """;
                user.Id = await connection.ExecuteScalarAsync<int>(query, user);

                return user;
            }
        }

        /// <summary>Deletes a user and the user's dependent data.</summary>
        /// <param name="id">The user identifier.</param>
        /// <returns><see langword="true"/> when a user was deleted.</returns>
        public async Task<bool> DeleteAsync(int id)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                using var transaction = connection.BeginTransaction();

                try
                {
                    await connection.ExecuteAsync(
                        "DELETE FROM PreviouslyMade WHERE userID = @Id",
                        new { Id = id },
                        transaction);
                    await connection.ExecuteAsync(
                        "DELETE FROM Groceries WHERE UserId = @Id",
                        new { Id = id },
                        transaction);
                    await connection.ExecuteAsync(
                        "DELETE FROM Recipes WHERE UserId = @Id",
                        new { Id = id },
                        transaction);

                    int rowsDeleted = await connection.ExecuteAsync(
                        "DELETE FROM Users WHERE Id = @Id",
                        new { Id = id },
                        transaction);

                    transaction.Commit();
                    return rowsDeleted > 0;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        /// <summary>Gets a user by identifier.</summary>
        /// <param name="id">The user identifier.</param>
        /// <returns>The user, or <see langword="null"/>.</returns>
        public async Task<User?> GetByIdAsync(int id)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = """
                    SELECT Id, Username, Email, PasswordHash
                    FROM Users 
                    WHERE Id = @Id
                    """;

                var user = await connection.QueryFirstOrDefaultAsync<User>(query, new { Id = id });

                return user;
            }
        }

        /// <summary>Gets a user by username.</summary>
        /// <param name="username">The username.</param>
        /// <returns>The user, or <see langword="null"/>.</returns>
        public async Task<User?> GetByUsernameAsync(string username)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = """
                    SELECT Id, Username, Email, PasswordHash
                    FROM Users 
                    WHERE Username = @Username
                    """;

                var user = await connection.QueryFirstOrDefaultAsync<User>(query, new { Username = username });

                return user;
            }
        }
        /// <summary>Gets a user by email address.</summary>
        /// <param name="email">The email address.</param>
        /// <returns>The user, or <see langword="null"/>.</returns>
        public async Task<User?> GetByEmailAsync(string email)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = """
                    SELECT Id, Username, Email, PasswordHash
                    FROM Users 
                    WHERE Email = @Email
                    """;

                var user = await connection.QueryFirstOrDefaultAsync<User>(query, new { Email = email });

                return user;
            }
        }
    }
}
