using KitchenLib.Interfaces.Services;
using KitchenLib.Models;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json.Serialization;

namespace KitchenLib.Services
{
    /// <summary>
    /// Retrieves product information from Open Food Facts.
    /// </summary>
    public class OpenFoodFactsService : IProductInfoProvider
    {
        private readonly HttpClient _httpClient;
        private static readonly SemaphoreSlim _requestGate = new(1, 1);
        private static readonly TimeSpan _requestInterval = TimeSpan.FromSeconds(6);
        private static DateTimeOffset _nextAllowedRequest = DateTimeOffset.MinValue;

        /// <summary>
        /// Initializes the service.
        /// </summary>
        /// <param name="httpClient">The HTTP client used for requests.</param>
        public OpenFoodFactsService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        /// <summary>
        /// Gets normalized product information for a barcode.
        /// </summary>
        /// <param name="barcode">The product barcode.</param>
        /// <returns>The product information.</returns>
        public async Task<ProductInfo> GetByBarcodeAsync(string barcode)
        {
            await WaitForRateLimitAsync();

            var response = await _httpClient.GetAsync(barcode + ".json");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();

            var openFoodFactsResponse = System.Text.Json.JsonSerializer.Deserialize<OpenFoodFactsResponse>(content);

            var keywords = openFoodFactsResponse?.Product?.Keywords.Concat(openFoodFactsResponse?.Product?.CategoriesTags) ?? new List<string> { "Unknown" };

            return new ProductInfo
            {
                Barcode = barcode,
                Name = openFoodFactsResponse?.Product?.Name ?? "Unknown Product",
                Brand = openFoodFactsResponse?.Product?.Brands ?? "Unknown",
                Categories = string.Join(", ", keywords)
            };
        }

        private static async Task WaitForRateLimitAsync()
        {
            await _requestGate.WaitAsync();
            try
            {
                TimeSpan delay = _nextAllowedRequest - DateTimeOffset.UtcNow;
                if (delay > TimeSpan.Zero)
                {
                    await Task.Delay(delay);
                }

                _nextAllowedRequest = DateTimeOffset.UtcNow + _requestInterval;
            }
            finally
            {
                _requestGate.Release();
            }
        }

    }
}
