using KitchenLib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace KitchenLib.Interfaces.Services
{
    /// <summary>Classifies product information as an ingredient.</summary>
    public interface IIngredientClassifier
    {
        /// <summary>Finds the best matching ingredient.</summary>
        /// <param name="productInfo">The product information to classify.</param>
        /// <returns>The matching ingredient, or <see langword="null"/> when no match exists.</returns>
        Task<Ingredient?> ClassifyAsync(ProductInfo productInfo);
    }
}
