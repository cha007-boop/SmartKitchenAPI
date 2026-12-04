using SmartKitchenApp.Models;
using SmartKitchenApp.Services;

namespace SmartKitchenApp;

public partial class EditGroceryPage : ContentPage
{
    private readonly SmartKitchenApiClient _api;
    private readonly Grocery _grocery;

    public EditGroceryPage(SmartKitchenApiClient api, Grocery grocery)
    {
        InitializeComponent();
        _api = api;
        _grocery = grocery;
        NameEntry.Text = grocery.Name;
        IngredientEntry.Text = grocery.Ingredient;
        QuantityEntry.Text = grocery.Quantity.ToString();
    }

    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameEntry.Text) ||
            !int.TryParse(QuantityEntry.Text, out var quantity) || quantity < 0)
        {
            StatusLabel.Text = "Enter a name and a non-negative quantity.";
            return;
        }

        BusyIndicator.IsVisible = true;
        BusyIndicator.IsRunning = true;
        StatusLabel.Text = string.Empty;

        try
        {
            await _api.UpdateGroceryAsync(_grocery.Id, new GroceryUpdateRequest(
                NameEntry.Text.Trim(),
                _grocery.Barcode,
                quantity,
                string.IsNullOrWhiteSpace(IngredientEntry.Text) ? null : IngredientEntry.Text.Trim()));

            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            StatusLabel.Text = ex.Message;
        }
        finally
        {
            BusyIndicator.IsVisible = false;
            BusyIndicator.IsRunning = false;
        }
    }
}
