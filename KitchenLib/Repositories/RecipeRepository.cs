using KitchenLib.Interfaces.Repositories;
using KitchenLib.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace KitchenLib.Repositories
{
    public class RecipeRepository : IRecipeRepository
    {
        private readonly string _connectionString;

        public RecipeRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IEnumerable<Recipe>> GetAllAsync(int userId)
        {
            List<Recipe> recipes = new List<Recipe>();
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                SqlCommand command = new SqlCommand("SELECT * FROM Recipes WHERE UserId = @UserId OR UserId IS NULL", connection);
                command.Parameters.AddWithValue("@UserId", userId);
                SqlDataReader reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    Recipe recipe = MapReaderToRecipe(reader);
                    recipes.Add(recipe);
                }
            }
            return recipes;
        }

        public async Task<Recipe?> GetByIdAsync(int id, int userId)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                SqlCommand command = new SqlCommand("SELECT * FROM Recipes WHERE Id = @Id AND UserID = @UserId OR UserId IS NULL", connection);
                command.Parameters.AddWithValue("@Id", id);
                command.Parameters.AddWithValue("@UserId", userId);
                SqlDataReader reader = await command.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return MapReaderToRecipe(reader);
                }
            }
            return null;
        }

        private Recipe MapReaderToRecipe(SqlDataReader reader)
        {

            List<string> ingredientStrings = new List<string>();
            List<string> measures = new List<string>();
            for (int i = 1; i <= 20; i++)
            {
                string ingredientColumnName = $"strIngredient{i}";
                string measureColumnName = $"strMeasure{i}";

                if (!reader.IsDBNull(reader.GetOrdinal(ingredientColumnName)))
                {
                    string ingredient = reader.GetString(ingredientColumnName);
                    ingredientStrings.Add(ingredient);
                }

                if (!reader.IsDBNull(reader.GetOrdinal(measureColumnName)))
                {
                    string measure = reader.GetString(measureColumnName);
                    measures.Add(measure);
                }
            }

            return new Recipe
            {
                Id = reader.GetInt32("Id"),
                Name = reader.GetString("Name"),
                AlternateName = reader.IsDBNull(reader.GetOrdinal("AlternateName")) ? null : reader.GetString("AlternateName"),
                Category = reader.IsDBNull(reader.GetOrdinal("Category")) ? null : reader.GetString("Category"),
                Area = reader.IsDBNull(reader.GetOrdinal("Area")) ? null : reader.GetString("Area"),
                Country = reader.IsDBNull(reader.GetOrdinal("Country")) ? null : reader.GetString("Country"),
                Instructions = reader.IsDBNull(reader.GetOrdinal("Instructions")) ? null : reader.GetString("Instructions"),
                ThumbnailUrl = reader.IsDBNull(reader.GetOrdinal("ThumbUrl")) ? null : reader.GetString("ThumbUrl"),
                Tags = reader.IsDBNull(reader.GetOrdinal("Tags")) ? null : reader.GetString("Tags"),
                YoutubeUrl = reader.IsDBNull(reader.GetOrdinal("YoutubeUrl")) ? null : reader.GetString("YoutubeUrl"),
                IngredientStrings = ingredientStrings,
                Measures = measures
            };
        }
        public async Task<Recipe> AddAsync(Recipe recipe)
        {
            int ingredientCount = recipe.IngredientStrings.Count;
            ArgumentNullException.ThrowIfNull(recipe);
            ValidateRecipe(recipe);

            var columns = new List<string>
            {
                "Name",
                "AlternateName",
                "Category",
                "Area",
                "Country",
                "Instructions",
                "ThumbUrl",
                "Tags",
                "YoutubeUrl"
            };

            var parameters = new List<string>
            {
                "@Name",
                "@AlternateName",
                "@Category",
                "@Area",
                "@Country",
                "@Instructions",
                "@ThumbUrl",
                "@Tags",
                "@YoutubeUrl"
            };

            for (var i = 1; i <= ingredientCount; i++)
            {
                columns.Add($"strIngredient{i}");
                columns.Add($"strMeasure{i}");
                parameters.Add($"@Ingredient{i}");
                parameters.Add($"@Measure{i}");
            }

            var sql = $"""
                INSERT INTO Recipes ({string.Join(", ", columns)})
                VALUES ({string.Join(", ", parameters)});
                SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            using var command = new SqlCommand(sql, connection);
            AddRecipeParameters(command, recipe);

            recipe.Id = Convert.ToInt32(await command.ExecuteScalarAsync());
            return recipe;
        }

        public async Task<Recipe?> UpdateAsync(int id, int userId, Recipe recipe)
        {
            int ingredientCount = recipe.IngredientStrings.Count;
            ArgumentNullException.ThrowIfNull(recipe);
            ValidateRecipe(recipe);

            var existingRecipe = await GetByIdAsync(id, userId);
            if (existingRecipe is null)
            {
                return null;
            }

            var assignments = new List<string>
            {
                "Name = @Name",
                "AlternateName = @AlternateName",
                "Category = @Category",
                "Area = @Area",
                "Country = @Country",
                "Instructions = @Instructions",
                "ThumbUrl = @ThumbUrl",
                "Tags = @Tags",
                "YoutubeUrl = @YoutubeUrl"
            };

            for (var i = 1; i <= ingredientCount; i++)
            {
                assignments.Add($"strIngredient{i} = @Ingredient{i}");
                assignments.Add($"strMeasure{i} = @Measure{i}");
            }

            var sql = $"""
                UPDATE Recipes
                SET {string.Join(", ", assignments)}
                WHERE Id = @Id;
            """;

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);
            AddRecipeParameters(command, recipe);

            await command.ExecuteNonQueryAsync();

            recipe.Id = id;
            return recipe;
        }

        public async Task<Recipe?> DeleteAsync(int id, int userId)
        {
            var recipe = await GetByIdAsync(id, userId);
            if (recipe is null)
            {
                return null;
            }

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            using var command = new SqlCommand(
                "DELETE FROM Recipes " +
                "WHERE Id = @Id " +
                "AND UserId = @UserId", connection);

            command.Parameters.AddWithValue("@Id", id);
            command.Parameters.AddWithValue("@UserId", userId);
            await command.ExecuteNonQueryAsync();

            return recipe;
        }

        private static void AddRecipeParameters(SqlCommand command, Recipe recipe)
        {
            int ingredientCount = recipe.IngredientStrings.Count;

            command.Parameters.AddWithValue("@Name", recipe.Name);
            command.Parameters.AddWithValue("@AlternateName", ToDbValue(recipe.AlternateName));
            command.Parameters.AddWithValue("@Category", ToDbValue(recipe.Category));
            command.Parameters.AddWithValue("@Area", ToDbValue(recipe.Area));
            command.Parameters.AddWithValue("@Country", ToDbValue(recipe.Country));
            command.Parameters.AddWithValue("@Instructions", ToDbValue(recipe.Instructions));
            command.Parameters.AddWithValue("@ThumbUrl", ToDbValue(recipe.ThumbnailUrl));
            command.Parameters.AddWithValue("@Tags", ToDbValue(recipe.Tags));
            command.Parameters.AddWithValue("@YoutubeUrl", ToDbValue(recipe.YoutubeUrl));

            for (var i = 1; i <= ingredientCount; i++)
            {
                var ingredient = recipe.IngredientStrings.ElementAtOrDefault(i - 1);
                var measure = recipe.Measures.ElementAtOrDefault(i - 1);

                command.Parameters.AddWithValue(
                    $"@Ingredient{i}",
                    ToDbValue(ingredient));

                command.Parameters.AddWithValue(
                    $"@Measure{i}",
                    ToDbValue(measure));
            }
        }

        private static void ValidateRecipe(Recipe recipe)
        {
            if (string.IsNullOrWhiteSpace(recipe.Name))
            {
                throw new ArgumentException("Recipes name is required.", nameof(recipe));
            }
            if (recipe.IngredientStrings is null || recipe.IngredientStrings.Count > 20)
            {
                throw new ArgumentException("A recipes must have between 0 and 20 ingredients.", nameof(recipe));
            }
            if (recipe.Measures is null || recipe.Measures.Count > 20)
            {
                throw new ArgumentException("A recipes can have no more than 20 measures.", nameof(recipe));
            }
        }

        private static object ToDbValue(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? DBNull.Value
                : value;
        }
    }
}
