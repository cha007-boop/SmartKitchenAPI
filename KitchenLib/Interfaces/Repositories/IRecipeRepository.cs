using KitchenLib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace KitchenLib.Interfaces.Repositories
{
    public interface IRecipeRepository
    {
        Task<Recipe?> GetByIdAsync(int id, int userId);
        Task<IEnumerable<Recipe>> GetAllAsync(int userId);
        Task<Recipe> AddAsync(Recipe recipe);
        Task<Recipe?> UpdateAsync(int id, int userId, Recipe recipe);
        Task<Recipe?> DeleteAsync(int id, int userId);
        Task<IEnumerable<Recipe>> GetAllPreviouslyAsync(int userId);
        Task CreatePreviouslyEntryAsync(int userId, int recipeId);
    }
}
    