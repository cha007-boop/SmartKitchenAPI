using KitchenLib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace KitchenLib.Interfaces.Services
{
    public interface IGroceryService
    {
        Task<Grocery?> ProcessScanAsync(string barcode, ScanMode mode, int userId);
        Task<Grocery?> GetByIdAsync(int id, int userId);
        Task<IEnumerable<Grocery>> GetAllAsync(int userId);
        Task<Grocery> ManuelAddAsync(string name, string ingredient, int quantity, int userId);
        Task<Grocery?> UpdateAsync(int id, Grocery updatedGrocery, int userId);

    }
}
