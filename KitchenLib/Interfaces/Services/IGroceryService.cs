using KitchenLib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace KitchenLib.Interfaces.Services
{
    /// <summary>Coordinates grocery inventory operations.</summary>
    public interface IGroceryService
    {
        /// <summary>Processes a barcode scan by adding or subtracting inventory.</summary>
        /// <param name="barcode">The scanned barcode.</param>
        /// <param name="mode">The inventory operation.</param>
        /// <param name="userId">The owner identifier.</param>
        /// <returns>The affected grocery, or <see langword="null"/> when unavailable.</returns>
        Task<Grocery?> ProcessScanAsync(string barcode, ScanMode mode, int userId);
        /// <summary>Gets a grocery owned by a user.</summary>
        /// <param name="id">The grocery identifier.</param>
        /// <param name="userId">The owner identifier.</param>
        /// <returns>The grocery, or <see langword="null"/> when not found.</returns>
        Task<Grocery?> GetByIdAsync(int id, int userId);
        /// <summary>Gets all groceries owned by a user.</summary>
        /// <param name="userId">The owner identifier.</param>
        /// <returns>The user's groceries.</returns>
        Task<IEnumerable<Grocery>> GetAllAsync(int userId);
        /// <summary>Creates a grocery from manually entered values.</summary>
        /// <param name="name">The grocery name.</param>
        /// <param name="ingredient">The ingredient classification.</param>
        /// <param name="quantity">The quantity.</param>
        /// <param name="userId">The owner identifier.</param>
        /// <returns>The created grocery.</returns>
        Task<Grocery> ManuelAddAsync(string name, string ingredient, int quantity, int userId);
        /// <summary>Updates a grocery owned by a user.</summary>
        /// <param name="id">The grocery identifier.</param>
        /// <param name="updatedGrocery">The updated values.</param>
        /// <param name="userId">The owner identifier.</param>
        /// <returns>The updated grocery, or <see langword="null"/> when not found.</returns>
        Task<Grocery?> UpdateAsync(int id, Grocery updatedGrocery, int userId);

    }
}
