using System.Text.Json.Serialization;

namespace SmartKitchenApp.Models;

public sealed record AuthRequest(string Username, string Password);

public sealed record RegisterRequest(string Username, string Password, string Email);

public sealed class AuthResponse
{
    public string Token { get; set; } = string.Empty;
}

public sealed class Grocery
{
    public int Id { get; set; }
    public string? Barcode { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string? Ingredient { get; set; }
    public string? Category { get; set; }
    public int UserId { get; set; }
}

public sealed record ManualGroceryRequest(string Name, string Ingredient, int Quantity);

public sealed record GroceryUpdateRequest(string Name, string? Barcode, int Quantity, string? Ingredient);

public sealed record ScanRequest(string Barcode, ScanMode Mode);

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ScanMode
{
    Add,
    Subtract
}

public sealed class Recipe
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Category { get; set; }
    public string? Area { get; set; }
    public string? Instructions { get; set; }
    public string? ThumbnailUrl { get; set; }
    public List<string> IngredientStrings { get; set; } = [];
    public List<string> Measures { get; set; } = [];
}
