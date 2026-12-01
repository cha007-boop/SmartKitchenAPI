using KitchenLib.Interfaces.Repositories;
using KitchenLib.Interfaces.Services;
using KitchenLib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace KitchenLib.Services
{
    public class GroceryService : IGroceryService
    {
        private readonly IGroceryRepository _groceryRepository;
        private readonly IProductInfoProvider _productInfoProvider;
        private readonly IIngredientClassifier _ingredientClassifier;

        public GroceryService(
            IGroceryRepository groceryRepository,
            IProductInfoProvider productInfoProvider,
            IIngredientClassifier ingredientClassifier)
        {
            _groceryRepository = groceryRepository;
            _productInfoProvider = productInfoProvider;
            _ingredientClassifier = ingredientClassifier;
        }

        public async Task<Grocery?> ProcessScanAsync(string barcode, ScanMode mode, int userId)
        {
            Grocery? grocery = await _groceryRepository.GetByBarcodeAsync(barcode, userId);
            if (mode == ScanMode.Add)
            {
                if (grocery != null)
                {
                    grocery.Quantity += 1;
                    await _groceryRepository.UpdateAsync(grocery.Id, grocery, userId);
                }
                else
                {
                    ProductInfo productInfo = null;
                    Ingredient? ingredient = null;

                    try 
                    {
                        productInfo = await _productInfoProvider.GetByBarcodeAsync(barcode);
                        ingredient = await _ingredientClassifier.ClassifyAsync(productInfo);
                    }
                    catch (HttpRequestException ex)
                    {
                        productInfo = new ProductInfo
                        {
                            Barcode = barcode,
                            Name = "Unknown Product",
                            Categories = "Unknown",
                            Brand = "Unknown"
                        };
                        ingredient = new Ingredient { Id = 0, Name = "Unknown" };
                    }
                    catch (ArgumentException)
                    {
                        ingredient = new Ingredient { Id = 0, Name = "Unknown" };
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"An error occurred while processing the scan for barcode {barcode}.", ex);
                    }
                    finally
                    {
                        grocery = new Grocery
                        {
                            Barcode = barcode,
                            Name = productInfo.Name,
                            Quantity = 1,
                            Ingredient = ingredient?.Name,
                            Category = productInfo?.Categories,
                            UserId = userId
                        };

                        await _groceryRepository.AddAsync(grocery);
                    }
                }
            }
            else if (mode == ScanMode.Subtract)
            {
                if (grocery != null && grocery.Quantity > 0)
                {
                    grocery.Quantity -= 1;
                    await _groceryRepository.UpdateAsync(grocery.Id, grocery, userId);
                }
                else { throw new ArgumentException("Grocery not found or insufficient quantity."); }
            }
            return grocery;
        }
        public Task<Grocery?> GetByIdAsync(int id, int userId)
        {
            return _groceryRepository.GetByIdAsync(id, userId);
        }
        public Task<IEnumerable<Grocery>> GetAllAsync(int userId)
        {
            return _groceryRepository.GetAllAsync(userId);
        }

        public async Task<Grocery> ManuelAddAsync(string name, string ingredient, int quantity, int userId)
        {
            ProductInfo productInfo = new ProductInfo { Barcode = "", Brand = "", Categories = ingredient, Name = name };

            Ingredient ingredientResult = new Ingredient();
            try
            {
                ingredientResult = await _ingredientClassifier.ClassifyAsync(productInfo);
            }
            catch (ArgumentException)
            {
                ingredientResult = new Ingredient { Id = 0, Name = ingredient };
            }

            return await _groceryRepository.AddAsync(new Grocery
            {
                Ingredient = ingredientResult.Name,
                Name = name,
                Quantity = quantity,
                UserId = userId
            });
        }

        public async Task<Grocery?> UpdateAsync(int id, Grocery updatedGrocery, int userId)
        {
            Grocery? existingGrocery = await _groceryRepository.GetByIdAsync(id, userId);
            if (existingGrocery == null)
            {
                return null;
            }
            string? ingredient = "";
            try
            {
                ProductInfo productInfo = new ProductInfo
                {
                    Name = updatedGrocery.Name,
                    Categories = updatedGrocery.Ingredient
                };
                ingredient = (await _ingredientClassifier.ClassifyAsync(productInfo)).Name;
            }
            catch (ArgumentException)
            {
                ingredient = updatedGrocery.Ingredient;
            }

            existingGrocery.Name = updatedGrocery.Name;
            existingGrocery.Barcode = updatedGrocery.Barcode ?? existingGrocery.Barcode;
            existingGrocery.Quantity = updatedGrocery.Quantity;
            existingGrocery.Ingredient = ingredient;
            existingGrocery.Category = updatedGrocery.Category ?? existingGrocery.Category;
            return await _groceryRepository.UpdateAsync(id, existingGrocery, userId);
        }

    }
}
