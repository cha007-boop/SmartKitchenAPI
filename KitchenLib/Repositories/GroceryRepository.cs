using KitchenLib.Interfaces.Repositories;
using KitchenLib.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace KitchenLib.Repositories
{
    /// <summary>Stores grocery inventory in SQL Server.</summary>
    public class GroceryRepository : IGroceryRepository
    {
        private string _connectionString;

        /// <summary>Initializes the repository.</summary>
        /// <param name="connectionString">The SQL Server connection string.</param>
        public GroceryRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Always call inside a try-catch
        /// <summary>Adds a grocery.</summary>
        /// <param name="grocery">The grocery to persist.</param>
        /// <returns>The persisted grocery.</returns>
        public async Task<Grocery> AddAsync(Grocery grocery)
        {
            ArgumentNullException.ThrowIfNull(grocery);
            if (grocery.Name == null) throw new ArgumentException("Name can't be null");
            if (grocery.Quantity < 1) throw new ArgumentOutOfRangeException("Quantity must be at least 1");

            
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                SqlCommand command = new SqlCommand(@"INSERT INTO Groceries (Barcode, Name, Quantity, Ingredient, Category, UserId)
                    VALUES (@Barcode, @Name, @Quantity, @Ingredient, @Category, @UserId)
                    SELECT CAST(SCOPE_IDENTITY() AS INT)", connection);
                command.Parameters.AddWithValue("@Barcode", (string.IsNullOrWhiteSpace(grocery.Barcode) ? DBNull.Value: grocery.Barcode));
                command.Parameters.AddWithValue("@Name", grocery.Name);
                command.Parameters.AddWithValue("@Quantity", grocery.Quantity);
                command.Parameters.AddWithValue("@Ingredient", (string.IsNullOrWhiteSpace(grocery.Ingredient) ? DBNull.Value : grocery.Ingredient));
                command.Parameters.AddWithValue("@Category", (string.IsNullOrWhiteSpace(grocery.Category) ? DBNull.Value : grocery.Category));
                command.Parameters.AddWithValue("@UserId", grocery.UserId);

                var result = await command.ExecuteScalarAsync();
                grocery.Id = Convert.ToInt32(result);

                return grocery;
            }
        }

        /// <summary>Deletes a user's grocery.</summary>
        /// <param name="id">The grocery identifier.</param>
        /// <param name="userId">The owner identifier.</param>
        /// <returns>The deleted grocery, or <see langword="null"/>.</returns>
        public async Task<Grocery?> DeleteAsync(int id, int userId)
        {
            Grocery? grocery = await GetByIdAsync(id, userId);
            if (grocery == null) return null;

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                SqlCommand command = new SqlCommand(
                    @"DELETE FROM Groceries WHERE Id = @Id AND UserId = @UserId", connection);
                command.Parameters.AddWithValue("@Id", id);
                command.Parameters.AddWithValue("@UserId", userId);
                int rowsUpdated = await command.ExecuteNonQueryAsync();
            }

            return grocery;
        }

        /// <summary>Gets all groceries for a user.</summary>
        /// <param name="userId">The owner identifier.</param>
        /// <returns>The user's groceries.</returns>
        public async Task<IEnumerable<Grocery>> GetAllAsync(int userId)
        {
            List<Grocery> groceries = new List<Grocery>();
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                SqlCommand command = new SqlCommand(@"SELECT * FROM Groceries WHERE UserId = @UserId", connection);
                command.Parameters.AddWithValue("@UserId", userId);
                SqlDataReader reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    groceries.Add(GroceryReader(reader));
                }

            }
            return groceries;
        }

        /// <summary>Gets a user's grocery by barcode.</summary>
        /// <param name="barcode">The barcode.</param>
        /// <param name="userId">The owner identifier.</param>
        /// <returns>The grocery, or <see langword="null"/>.</returns>
        public async Task<Grocery?> GetByBarcodeAsync(string barcode, int userId)
        {
            Grocery? grocery = null;
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                SqlCommand command = new SqlCommand(@"SELECT * FROM Groceries WHERE Barcode = @Barcode AND UserId = @UserId", connection);
                command.Parameters.AddWithValue("@Barcode", barcode);
                command.Parameters.AddWithValue("@UserId", userId);
                SqlDataReader reader = await command.ExecuteReaderAsync();
                
                if (await reader.ReadAsync())
                {
                    grocery = GroceryReader(reader);
                }
                return grocery;
            }
        }

        /// <summary>Gets a user's grocery by identifier.</summary>
        /// <param name="id">The grocery identifier.</param>
        /// <param name="userId">The owner identifier.</param>
        /// <returns>The grocery, or <see langword="null"/>.</returns>
        public async Task<Grocery?> GetByIdAsync(int id, int userId)
        {
            Grocery? grocery = null;
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                SqlCommand command = new SqlCommand(@"SELECT * FROM Groceries WHERE Id = @Id AND UserId = @UserId", connection);
                command.Parameters.AddWithValue("@Id", id);
                command.Parameters.AddWithValue("@UserId", userId);
                SqlDataReader reader = await command.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    grocery = GroceryReader(reader);
                }
                return grocery;
            }
        }


        /// <summary>Updates a user's grocery.</summary>
        /// <param name="id">The grocery identifier.</param>
        /// <param name="grocery">The updated grocery.</param>
        /// <param name="userId">The owner identifier.</param>
        /// <returns>The updated grocery, or <see langword="null"/>.</returns>
        public async Task<Grocery?> UpdateAsync(int id, Grocery grocery, int userId)
        {
            Grocery? groceryToUpdate = await GetByIdAsync(id, userId);
            if (groceryToUpdate == null) return null;

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                SqlCommand command = new SqlCommand(@"UPDATE Groceries SET Name = @Name, Barcode = @Barcode, Quantity = @Quantity, Ingredient = @Ingredient, Category = @Category WHERE Id = @Id AND UserId = @UserId", connection);
                command.Parameters.AddWithValue("@Id", id);
                command.Parameters.AddWithValue("@Name", grocery.Name);
                command.Parameters.AddWithValue("@Barcode", grocery.Barcode ?? "");
                command.Parameters.AddWithValue("@Quantity", grocery.Quantity);
                command.Parameters.AddWithValue("@Ingredient", grocery.Ingredient ?? "");
                command.Parameters.AddWithValue("@Category", grocery.Category ?? "");
                command.Parameters.AddWithValue("@UserId", userId);
                await command.ExecuteNonQueryAsync();
            }

            return grocery;
        }

        private Grocery GroceryReader(SqlDataReader reader)
        {
            Grocery grocery = new Grocery
            {
                Id = reader.GetInt32("Id"),
                Name = reader.GetString("Name"),
                Barcode = reader.IsDBNull("Barcode") ? null : reader.GetString("Barcode"),
                Quantity = reader.GetInt32("Quantity"),
                Ingredient = reader.IsDBNull("Ingredient") ? null : reader.GetString("Ingredient"),
                Category = reader.IsDBNull("Category") ? null : reader.GetString("Category"),
                UserId = reader.IsDBNull("UserId") ? 0 : reader.GetInt32("UserId")
            };
            return grocery;
        }
    }
}
