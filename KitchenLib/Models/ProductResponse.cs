using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.Json.Serialization;

namespace KitchenLib.Models
{
    /// <summary>Represents the product payload returned by Open Food Facts.</summary>
    [ExcludeFromCodeCoverage]
    public sealed class ProductResponse
    {
        /// <summary>The English product name.</summary>
        [JsonPropertyName("product_name_en")]
        public string? Name { get; set; }

        /// <summary>Search keywords associated with the product.</summary>
        [JsonPropertyName("_keywords")]
        public List<string> Keywords { get; set; } = [];

        /// <summary>The product brands.</summary>
        [JsonPropertyName("brands")]
        public string? Brands { get; set; }

        /// <summary>Category tags associated with the product.</summary>
        [JsonPropertyName("categories_tags")]
        public List<string> CategoriesTags { get; set; } = [];
    }
}
