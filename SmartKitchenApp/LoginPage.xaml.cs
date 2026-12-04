using SmartKitchenApp.Services;

namespace SmartKitchenApp;

public partial class LoginPage : ContentPage
{
    private readonly SmartKitchenApiClient _api;

    public LoginPage(SmartKitchenApiClient api)
    {
        InitializeComponent();
        _api = api;
    }

    private async void OnLoginClicked(object? sender, EventArgs e)
    {
        await AuthenticateAsync(false);
    }

    private async void OnRegisterClicked(object? sender, EventArgs e)
    {
        await AuthenticateAsync(true);
    }

    private async Task AuthenticateAsync(bool register)
    {
        if (string.IsNullOrWhiteSpace(UsernameEntry.Text) || string.IsNullOrWhiteSpace(PasswordEntry.Text))
        {
            StatusLabel.Text = "Username and password are required.";
            return;
        }

        SetBusy(true);
        try
        {
            if (register)
            {
                await _api.RegisterAsync(UsernameEntry.Text, PasswordEntry.Text, EmailEntry.Text ?? string.Empty);
            }
            else
            {
                await _api.LoginAsync(UsernameEntry.Text, PasswordEntry.Text);
            }

            await Shell.Current.GoToAsync("//AppTabs/MainPage");
        }
        catch (Exception ex)
        {
            StatusLabel.Text = ex.Message;
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void SetBusy(bool busy)
    {
        BusyIndicator.IsVisible = busy;
        BusyIndicator.IsRunning = busy;
    }
}
