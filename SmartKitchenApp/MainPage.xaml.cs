using SmartKitchenApp.Models;
using SmartKitchenApp.Services;

namespace SmartKitchenApp;

public partial class MainPage : ContentPage
{
    private readonly SmartKitchenApiClient _api;

    public MainPage(SmartKitchenApiClient api)
    {
        InitializeComponent();
        _api = api;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadDataAsync();
    }

    private async void OnRefreshClicked(object? sender, EventArgs e)
    {
        await LoadDataAsync();
    }

    private async void OnAddManualClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameEntry.Text) || string.IsNullOrWhiteSpace(IngredientEntry.Text) ||
            !int.TryParse(QuantityEntry.Text, out var quantity) || quantity <= 0)
        {
            StatusLabel.Text = "Enter a name, ingredient, and positive quantity.";
            return;
        }

        await ExecuteAsync(async () =>
        {
            await _api.AddManualGroceryAsync(new ManualGroceryRequest(NameEntry.Text, IngredientEntry.Text, quantity));
            NameEntry.Text = string.Empty;
            IngredientEntry.Text = string.Empty;
            QuantityEntry.Text = "1";
            await LoadDataAsync();
        });
    }

    private async void OnScanAddClicked(object? sender, EventArgs e)
    {
        await ScanAsync(ScanMode.Add);
    }

    private async void OnScanSubtractClicked(object? sender, EventArgs e)
    {
        await ScanAsync(ScanMode.Subtract);
    }

    private async Task ScanAsync(ScanMode mode)
    {
        if (string.IsNullOrWhiteSpace(BarcodeEntry.Text))
        {
            StatusLabel.Text = "Enter a barcode.";
            return;
        }

        await ExecuteAsync(async () =>
        {
            await _api.ScanAsync(new ScanRequest(BarcodeEntry.Text, mode));
            BarcodeEntry.Text = string.Empty;
            await LoadDataAsync();
        });
    }

    private async Task LoadDataAsync()
    {
        await ExecuteAsync(async () =>
        {
            GroceriesView.ItemsSource = await _api.GetGroceriesAsync();
            RecipesView.ItemsSource = await _api.GetRecipesAsync();
        });
    }

    private async Task ExecuteAsync(Func<Task> action)
    {
        try
        {
            StatusLabel.Text = string.Empty;
            await action();
        }
        catch (Exception ex)
        {
            StatusLabel.Text = ex.Message;
        }
    }

    private async void OnLogoutClicked(object? sender, EventArgs e)
    {
        await _api.LogoutAsync();
        await Shell.Current.GoToAsync("//LoginPage");
    }
}
