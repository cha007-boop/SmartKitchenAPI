using KitchenLib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace KitchenLib.Interfaces.Repositories
{
    public interface IGroceryRepository
    {
        Task<Grocery> AddAsync(Grocery grocery);
        Task<Grocery?> GetByIdAsync(int id, int userId);
        Task<Grocery?> GetByBarcodeAsync(string barcode, int userId);
        Task<IEnumerable<Grocery>> GetAllAsync(int userId);
        Task<Grocery?> UpdateAsync(int id, Grocery grocery, int userId);
        Task<Grocery?> DeleteAsync(int id, int userId);
    }
}
