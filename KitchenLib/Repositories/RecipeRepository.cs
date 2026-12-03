using KitchenLib.Interfaces.Repositories;
using KitchenLib.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace KitchenLib.Repositories
{
    /// <summary>Stores recipes and previously prepared recipe entries in SQL Server.</summary>
    public class RecipeRepository : IRecipeRepository
    {
        private readonly string _connectionString;

        /// <summary>Initializes the repository.</summary>
        /// <param name="connectionString">The SQL Server connection string.</param>
        public RecipeRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>Gets recipes available to a user.</summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>The available recipes.</returns>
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

        /// <summary>Gets a recipe available to a user.</summary>
        /// <param name="id">The recipe identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>The recipe, or <see langword="null"/>.</returns>
        public async Task<Recipe?> GetByIdAsync(int id, int userId)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                SqlCommand command = new SqlCommand("SELECT * FROM Recipes WHERE Id = @Id AND (UserID = @UserId OR UserId IS NULL)", connection);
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
                Measures = measures,
                UserId = reader.IsDBNull(reader.GetOrdinal("UserId")) ? null : reader.GetInt32("UserId"),
            };
        }
        /// <summary>Adds a recipe.</summary>
        /// <param name="recipe">The recipe to persist.</param>
        /// <returns>The persisted recipe.</returns>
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
                "YoutubeUrl",
                "UserId"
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
                "@YoutubeUrl",
                "@UserId"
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

        /// <summary>Updates a user's recipe.</summary>
        /// <param name="id">The recipe identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="recipe">The updated recipe.</param>
        /// <returns>The updated recipe, or <see langword="null"/>.</returns>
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

            // Update every slot so ingredients removed by the caller are cleared
            // instead of remaining as stale values in the database.
            for (var i = 1; i <= 20; i++)
            {
                assignments.Add($"strIngredient{i} = @Ingredient{i}");
                assignments.Add($"strMeasure{i} = @Measure{i}");
            }

            var sql = $"""
                UPDATE Recipes
                SET {string.Join(", ", assignments)}
                WHERE Id = @Id AND UserId = @UserId;
            """;

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);
            AddRecipeParameters(command, recipe, 20);

            await command.ExecuteNonQueryAsync();

            recipe.Id = id;
            return recipe;
        }

        /// <summary>Deletes a user's recipe.</summary>
        /// <param name="id">The recipe identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>The deleted recipe, or <see langword="null"/>.</returns>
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

        private static void AddRecipeParameters(SqlCommand command, Recipe recipe, int? parameterIngredientCount = null)
        {
            int ingredientCount = parameterIngredientCount ?? recipe.IngredientStrings.Count;

            command.Parameters.AddWithValue("@Name", recipe.Name);
            command.Parameters.AddWithValue("@AlternateName", ToDbValue(recipe.AlternateName));
            command.Parameters.AddWithValue("@Category", ToDbValue(recipe.Category));
            command.Parameters.AddWithValue("@Area", ToDbValue(recipe.Area));
            command.Parameters.AddWithValue("@Country", ToDbValue(recipe.Country));
            command.Parameters.AddWithValue("@Instructions", ToDbValue(recipe.Instructions));
            command.Parameters.AddWithValue("@ThumbUrl", ToDbValue(recipe.ThumbnailUrl));
            command.Parameters.AddWithValue("@Tags", ToDbValue(recipe.Tags));
            command.Parameters.AddWithValue("@YoutubeUrl", ToDbValue(recipe.YoutubeUrl));
            command.Parameters.AddWithValue("@UserId", ToDbValue(recipe.UserId?.ToString()));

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

        /// <summary>Gets recipes previously prepared by a user.</summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>The user's previously prepared recipes.</returns>
        public async Task<IEnumerable<Recipe>> GetAllPreviouslyAsync(int userId)
        {
            List<Recipe> PMRecipes = new List<Recipe>();
            List<int> recipeIds = new List<int>();
            
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                SqlCommand idCommand = new SqlCommand("select recipeID from PreviouslyMade where userID = @UserId order by timeMade desc", connection);
                idCommand.Parameters.AddWithValue("@UserId", userId);
                
                using (SqlDataReader idReader = await idCommand.ExecuteReaderAsync())
                {
                    while (await idReader.ReadAsync())
                    {
                        recipeIds.Add(idReader.GetInt32(0));
                    }
                }

                foreach (int recipeId in recipeIds)
                {
                    SqlCommand recipeCommand = new SqlCommand("select * from Recipes where Id = @Id", connection);
                    recipeCommand.Parameters.AddWithValue("@Id", recipeId);
                    using (SqlDataReader recipeReader = await recipeCommand.ExecuteReaderAsync())
                    {
                        if (await recipeReader.ReadAsync())
                        {
                            PMRecipes.Add(MapReaderToRecipe(recipeReader));
                        }
                    }
                }
            }

            return PMRecipes;
        }

        /// <summary>Records that a user prepared a recipe.</summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="recipeId">The recipe identifier.</param>
        public async Task CreatePreviouslyEntryAsync(int userId, int recipeId)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                SqlCommand createCommand = new SqlCommand("update PreviouslyMade set timeMade = sysdatetime() where userID = @UserId and recipeID = @RecipeId; if @@ROWCOUNT = 0 insert into PreviouslyMade (userID, recipeID, timeMade) values (@UserId, @RecipeId, sysdatetime())", connection);
                createCommand.Parameters.AddWithValue("@UserId", userId);
                createCommand.Parameters.AddWithValue("@RecipeId", recipeId);
                await createCommand.ExecuteNonQueryAsync();
            }
        }
    }
}
