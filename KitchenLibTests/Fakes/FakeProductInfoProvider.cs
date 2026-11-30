using KitchenLib.Interfaces.Services;
using KitchenLib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace KitchenLibTests.Fakes
{
    public class FakeProductInfoProvider : IProductInfoProvider
    {
        private readonly List<ProductInfo> _products = new List<ProductInfo>
        {
            new ProductInfo { Barcode = "123456789", Name = "Milk", Categories = "Dairy products, Milk", Brand = "Example Brand" },
            new ProductInfo { Barcode = "987654321", Name = "6 pieces of Chicken", Categories = "Chicken,Chicken breast,poultry"}
        };

        public Task<ProductInfo?> GetByBarcodeAsync(string barcode)
        {
            ProductInfo? product = _products
                .FirstOrDefault(p => p.Barcode == barcode);

            if (product == null)
            {
                throw new HttpRequestException($"Product with barcode {barcode} not found.");
            }

            return Task.FromResult(product);
        }
    }
}
