using System.Diagnostics.CodeAnalysis;

namespace KitchenLib.Models
{
    /// <summary>Represents an item in a user's grocery inventory.</summary>
    [ExcludeFromCodeCoverage]
    public class Grocery
    {
        #region Properties
        /// <summary>The grocery identifier.</summary>
        public int Id { get; set; }
        /// <summary>The product barcode.</summary>
        public string? Barcode { get; set; }
        /// <summary>The grocery name.</summary>
        public string Name { get; set; }
        /// <summary>The quantity in inventory.</summary>
        public int Quantity { get; set; }
        /// <summary>The ingredient classification.</summary>
        public string? Ingredient { get; set; }
        /// <summary>The grocery category.</summary>
        public string? Category { get; set; }
        /// <summary>The owning user identifier.</summary>
        public int UserId { get; set; }
        #endregion

        #region Constructors
        /// <summary>Initializes an empty grocery.</summary>
        public Grocery()
        {
            Id = 0;
            Barcode = "";
            Name = "";
            Quantity = 0;
            Ingredient = null;
            Category = null;
            UserId = 0;
        }
        /// <summary>Initializes a grocery with the specified values.</summary>
        public Grocery(int id, string? barcode, string name, int quantity, string? ingredient, string? category, int userId)
        {
            Id = id;
            Barcode = barcode;
            Name = name;
            Quantity = quantity;
            Ingredient = ingredient;
            Category = category;
            UserId = userId;
        }
        #endregion

    }
}
