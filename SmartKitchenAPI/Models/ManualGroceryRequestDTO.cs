namespace SmartKitchenAPI.Models
{
    /// <summary>Represents values for manually adding a grocery.</summary>
    /// <param name="Name">The grocery name.</param>
    /// <param name="Ingredient">The ingredient classification.</param>
    /// <param name="Quantity">The quantity.</param>
    public record ManualGroceryRequestDTO(
        string Name,
        string Ingredient,
        int Quantity
    )
    {
    }
}
