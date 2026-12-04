using SmartKitchenApp.Models;
using SmartKitchenApp.Services;

namespace SmartKitchenApp;

public partial class AddGroceryPage : ContentPage
{
    private readonly SmartKitchenApiClient _api;

    public AddGroceryPage(SmartKitchenApiClient api)
    {
        InitializeComponent();
        _api = api;
    }

    private async void OnAddClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameEntry.Text) ||
            string.IsNullOrWhiteSpace(IngredientEntry.Text) ||
            !int.TryParse(QuantityEntry.Text, out var quantity) || quantity <= 0)
        {
            StatusLabel.Text = "Enter a name, ingredient, and positive quantity.";
            return;
        }

        BusyIndicator.IsVisible = true;
        BusyIndicator.IsRunning = true;
        StatusLabel.Text = string.Empty;

        try
        {
            await _api.AddManualGroceryAsync(new ManualGroceryRequest(NameEntry.Text, IngredientEntry.Text, quantity));
            NameEntry.Text = string.Empty;
            IngredientEntry.Text = string.Empty;
            QuantityEntry.Text = "1";
            StatusLabel.TextColor = Color.FromArgb("#57774E");
            StatusLabel.Text = "Grocery added successfully.";
        }
        catch (Exception ex)
        {
            StatusLabel.TextColor = Color.FromArgb("#A85B4F");
            StatusLabel.Text = ex.Message;
        }
        finally
        {
            BusyIndicator.IsVisible = false;
            BusyIndicator.IsRunning = false;
        }
    }
}
