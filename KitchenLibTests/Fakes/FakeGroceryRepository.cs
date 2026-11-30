using KitchenLib.Interfaces.Repositories;
using KitchenLib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace KitchenLibTests.Fakes
{

    public class FakeGroceryRepository : IGroceryRepository
    {
        private readonly List<int> userIds = new List<int> { 1, 2 };
        private readonly List<Grocery> _groceries = new List<Grocery>();
        private int _nextId = 1;
        public FakeGroceryRepository()
        {
            _groceries.Add(new Grocery { Id = _nextId++, Name = "Whole Milk 1l", Barcode = "123456789", Quantity = 1, Ingredient = "Milk", UserId = userIds[0] });
        }

        public Task<Grocery> AddAsync(Grocery grocery)
        {
            grocery.Id = _nextId++;
            _groceries.Add(grocery);

            return Task.FromResult(grocery);
        }

        public Task<Grocery?> GetByIdAsync(int id, int userId)
        {
            var grocery = _groceries.FirstOrDefault(g => g.Id == id && g.UserId == userId);

            return Task.FromResult(grocery);
        }

        public Task<Grocery?> GetByBarcodeAsync(string barcode, int userId)
        {
            var grocery = _groceries.FirstOrDefault(g => g.Barcode == barcode && g.UserId == userId);

            return Task.FromResult(grocery);
        }

        public Task<IEnumerable<Grocery>> GetAllAsync(int userId)
        {
            return Task.FromResult<IEnumerable<Grocery>>(_groceries.Where(g => g.UserId == userId).ToList());
        }

        public Task<Grocery?> UpdateAsync(int id, Grocery grocery, int userId)
        {
            var existing = _groceries.FirstOrDefault(g => g.Id == id && g.UserId == userId);

            if (existing == null)
            {
                return Task.FromResult(existing);
            }

            existing.Name = grocery.Name;
            existing.Barcode = grocery.Barcode;
            existing.Quantity = grocery.Quantity;
            existing.Ingredient = grocery.Ingredient;

            return Task.FromResult(existing)!;
        }

        public Task<Grocery?> DeleteAsync(int id, int userId)
        {
            var grocery = _groceries.FirstOrDefault(g => g.Id == id && g.UserId == userId);

            if (grocery == null)
            {
                return Task.FromResult(grocery);
            }

            _groceries.Remove(grocery);

            return Task.FromResult(grocery)!;
        }
    }

}
