using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace KitchenLib.Models
{
    /// <summary>Describes an ingredient used to classify products.</summary>
    [ExcludeFromCodeCoverage]
    public class Ingredient
    {
        #region Properties
        /// <summary>The ingredient identifier.</summary>
        public int Id { get; set; }
        /// <summary>The ingredient name.</summary>
        public string Name { get; set; }
        /// <summary>The ingredient description.</summary>
        public string? Description { get; set; }
        /// <summary>The thumbnail image URL.</summary>
        public string? ThumbnailUrl { get; set; }
        /// <summary>The ingredient type.</summary>
        public string? Type { get; set; }
        #endregion

        #region Constructors
        /// <summary>Initializes an empty ingredient.</summary>
        public Ingredient()
        {
            Id = 0;
            Name = "";
            Description = "";
            ThumbnailUrl = null;
            Type = null;
        }
        /// <summary>Initializes an ingredient with the specified values.</summary>
        public Ingredient(int id, string name, string? description, string? thumbnailUrl, string? type)
        {
            Id = id;
            Name = name;
            Description = description;
            ThumbnailUrl = thumbnailUrl;
            Type = type;
        }
        #endregion

    }
}
