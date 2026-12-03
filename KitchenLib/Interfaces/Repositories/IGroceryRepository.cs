using KitchenLib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace KitchenLib.Interfaces.Repositories
{
    /// <summary>Provides persistence operations for groceries.</summary>
    public interface IGroceryRepository
    {
        /// <summary>Adds a grocery to the store.</summary>
        /// <param name="grocery">The grocery to add.</param>
        /// <returns>The persisted grocery.</returns>
        Task<Grocery> AddAsync(Grocery grocery);
        /// <summary>Gets a grocery owned by a user.</summary>
        /// <param name="id">The grocery identifier.</param>
        /// <param name="userId">The owner identifier.</param>
        /// <returns>The grocery, or <see langword="null"/> when it is not found.</returns>
        Task<Grocery?> GetByIdAsync(int id, int userId);
        /// <summary>Gets a grocery by barcode for a user.</summary>
        /// <param name="barcode">The product barcode.</param>
        /// <param name="userId">The owner identifier.</param>
        /// <returns>The grocery, or <see langword="null"/> when it is not found.</returns>
        Task<Grocery?> GetByBarcodeAsync(string barcode, int userId);
        /// <summary>Gets all groceries owned by a user.</summary>
        /// <param name="userId">The owner identifier.</param>
        /// <returns>The user's groceries.</returns>
        Task<IEnumerable<Grocery>> GetAllAsync(int userId);
        /// <summary>Updates a grocery owned by a user.</summary>
        /// <param name="id">The grocery identifier.</param>
        /// <param name="grocery">The updated values.</param>
        /// <param name="userId">The owner identifier.</param>
        /// <returns>The updated grocery, or <see langword="null"/> when it is not found.</returns>
        Task<Grocery?> UpdateAsync(int id, Grocery grocery, int userId);
        /// <summary>Deletes a grocery owned by a user.</summary>
        /// <param name="id">The grocery identifier.</param>
        /// <param name="userId">The owner identifier.</param>
        /// <returns>The deleted grocery, or <see langword="null"/> when it is not found.</returns>
        Task<Grocery?> DeleteAsync(int id, int userId);
    }
}
