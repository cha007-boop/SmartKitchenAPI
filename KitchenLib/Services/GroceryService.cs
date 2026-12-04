using KitchenLib.Interfaces.Repositories;
using KitchenLib.Interfaces.Services;
using KitchenLib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace KitchenLib.Services
{
    /// <summary>Coordinates grocery inventory and product classification.</summary>
    public class GroceryService : IGroceryService
    {
        private readonly IGroceryRepository _groceryRepository;
        private readonly IProductInfoProvider _productInfoProvider;
        private readonly IIngredientClassifier _ingredientClassifier;

        /// <summary>Initializes the grocery service.</summary>
        public GroceryService(
            IGroceryRepository groceryRepository,
            IProductInfoProvider productInfoProvider,
            IIngredientClassifier ingredientClassifier)
        {
            _groceryRepository = groceryRepository;
            _productInfoProvider = productInfoProvider;
            _ingredientClassifier = ingredientClassifier;
        }

        /// <summary>Processes a scanned barcode as an inventory addition or subtraction.</summary>
        /// <param name="barcode">The scanned barcode.</param>
        /// <param name="mode">The inventory operation.</param>
        /// <param name="userId">The owner identifier.</param>
        /// <returns>The affected grocery.</returns>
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
        /// <summary>Gets a user's grocery by identifier.</summary>
        /// <param name="id">The grocery identifier.</param>
        /// <param name="userId">The owner identifier.</param>
        /// <returns>The grocery, or <see langword="null"/>.</returns>
        public Task<Grocery?> GetByIdAsync(int id, int userId)
        {
            return _groceryRepository.GetByIdAsync(id, userId);
        }
        /// <summary>Gets all groceries for a user.</summary>
        /// <param name="userId">The owner identifier.</param>
        /// <returns>The user's groceries.</returns>
        public Task<IEnumerable<Grocery>> GetAllAsync(int userId)
        {
            return _groceryRepository.GetAllAsync(userId);
        }

        /// <summary>Adds a grocery using manually entered values.</summary>
        /// <param name="name">The grocery name.</param>
        /// <param name="ingredient">The ingredient value.</param>
        /// <param name="quantity">The quantity.</param>
        /// <param name="userId">The owner identifier.</param>
        /// <returns>The created grocery.</returns>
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

        /// <summary>Updates a user's grocery and reclassifies its ingredient.</summary>
        /// <param name="id">The grocery identifier.</param>
        /// <param name="updatedGrocery">The updated values.</param>
        /// <param name="userId">The owner identifier.</param>
        /// <returns>The updated grocery, or <see langword="null"/>.</returns>
        public async Task<Grocery?> UpdateAsync(int id, Grocery updatedGrocery, int userId)
        {
            Grocery? existingGrocery = await _groceryRepository.GetByIdAsync(id, userId);
            if (existingGrocery == null)
            {
                return null;
            }
            string? ingredient = "";

            if (string.IsNullOrWhiteSpace(updatedGrocery.Barcode) && updatedGrocery.Quantity < 1)
                return await _groceryRepository.DeleteAsync(id, userId);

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
