using Dapper;
using KitchenLib.Models;
using Microsoft.Data.SqlClient;
using SmartKitchenAPI;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace KitchenLib.Services
{
    public class Authenticator : IAuthenticator
    {
        private readonly string _connectionString;
        public Authenticator(string connectionString)
        {
            _connectionString = connectionString;
        }
        public async Task<User?> Authenticate(string username, string password)
        {
            //User user = new User();
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = """
                    SELECT Id, Username, Email, PasswordHash
                    FROM User 
                    WHERE Username = @Username
                    """;

                var user = await connection.QueryFirstOrDefaultAsync<User>(query, new { Username = username });

                if (user == null)
                    return null;

                bool passwordIsValid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);

                if (!passwordIsValid)
                    return null;

                return user;

            }
        }
    }
}
