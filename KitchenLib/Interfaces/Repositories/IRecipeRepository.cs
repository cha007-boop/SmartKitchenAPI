using KitchenLib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace KitchenLib.Interfaces.Repositories
{
    /// <summary>Provides persistence operations for recipes.</summary>
    public interface IRecipeRepository
    {
        /// <summary>Gets a recipe visible to a user.</summary>
        /// <param name="id">The recipe identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>The recipe, or <see langword="null"/> when not found.</returns>
        Task<Recipe?> GetByIdAsync(int id, int userId);
        /// <summary>Gets recipes visible to a user.</summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>The available recipes.</returns>
        Task<IEnumerable<Recipe>> GetAllAsync(int userId);
        /// <summary>Adds a recipe.</summary>
        /// <param name="recipe">The recipe to add.</param>
        /// <returns>The persisted recipe.</returns>
        Task<Recipe> AddAsync(Recipe recipe);
        /// <summary>Updates a user's recipe.</summary>
        /// <param name="id">The recipe identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="recipe">The updated recipe.</param>
        /// <returns>The updated recipe, or <see langword="null"/> when not found.</returns>
        Task<Recipe?> UpdateAsync(int id, int userId, Recipe recipe);
        /// <summary>Deletes a user's recipe.</summary>
        /// <param name="id">The recipe identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>The deleted recipe, or <see langword="null"/> when not found.</returns>
        Task<Recipe?> DeleteAsync(int id, int userId);
        /// <summary>Gets recipes previously prepared by a user.</summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>The previously prepared recipes.</returns>
        Task<IEnumerable<Recipe>> GetAllPreviouslyAsync(int userId);
        /// <summary>Records that a user prepared a recipe.</summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="recipeId">The recipe identifier.</param>
        Task CreatePreviouslyEntryAsync(int userId, int recipeId);
    }
}
    