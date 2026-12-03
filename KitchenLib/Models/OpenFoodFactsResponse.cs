using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.Json.Serialization;

namespace KitchenLib.Models
{
    /// <summary>Represents the response envelope returned by Open Food Facts.</summary>
    [ExcludeFromCodeCoverage]
    public sealed class OpenFoodFactsResponse
    {
        /// <summary>The product returned by the service.</summary>
        [JsonPropertyName("product")]
        public ProductResponse? Product { get; set; }
    }
}
