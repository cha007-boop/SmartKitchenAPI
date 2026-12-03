using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace KitchenLib.Models
{
    /// <summary>Normalized product information used by the application.</summary>
    [ExcludeFromCodeCoverage]
    public sealed class ProductInfo
    {
        /// <summary>The product barcode.</summary>
        public string Barcode { get; set; }
        /// <summary>The product name.</summary>
        public string Name { get; set; }
        /// <summary>The product brand.</summary>
        public string Brand { get; set; }
        /// <summary>The product categories.</summary>
        public string Categories { get; set; }
    }
}
