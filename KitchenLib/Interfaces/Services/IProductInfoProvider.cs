using KitchenLib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace KitchenLib.Interfaces.Services
{
    public interface IProductInfoProvider
    {
        /// <summary>
        /// Method for getting product information from a barcode
        /// </summary>
        /// <param name="barcode">The barcode to scan</param>
        /// <returns>A ProductInfo object with relevant information</returns>
        Task<ProductInfo> GetByBarcodeAsync(string barcode);
    }
}
