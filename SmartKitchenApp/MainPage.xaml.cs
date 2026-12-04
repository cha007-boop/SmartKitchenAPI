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

    private async void OnEditGroceryClicked(object? sender, EventArgs e)
    {
        if (sender is Button { CommandParameter: Grocery grocery })
        {
            await Navigation.PushAsync(new EditGroceryPage(_api, grocery));
        }
    }

    private async Task LoadDataAsync()
    {
        await ExecuteAsync(async () =>
        {
            GroceriesView.ItemsSource = await _api.GetGroceriesAsync();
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
