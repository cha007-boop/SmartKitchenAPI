namespace SmartKitchenAPI.Models
{
    /// <summary>Represents grocery values accepted by the update endpoint.</summary>
    /// <param name="Id">The grocery identifier.</param>
    /// <param name="Name">The grocery name.</param>
    /// <param name="Barcode">The optional barcode.</param>
    /// <param name="Quantity">The inventory quantity.</param>
    /// <param name="Ingredient">The optional ingredient classification.</param>
    public record GroceryDTO(
        int Id,
        string Name,
        string? Barcode,
        int Quantity,
        string? Ingredient
        )
    {
    }
}
