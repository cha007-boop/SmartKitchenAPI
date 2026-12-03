using KitchenLib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace KitchenLib.Interfaces.Repositories
{
    /// <summary>Provides read operations for ingredients.</summary>
    public interface IIngredientRepository
    {
        /// <summary>Gets an ingredient by identifier.</summary>
        /// <param name="id">The ingredient identifier.</param>
        /// <returns>The ingredient, or <see langword="null"/> when not found.</returns>
        Task<Ingredient?> GetByIdAsync(int id);
        /// <summary>Gets all ingredients.</summary>
        /// <returns>All available ingredients.</returns>
        Task<IEnumerable<Ingredient>> GetAllAsync();
    }
}
