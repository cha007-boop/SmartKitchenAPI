using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using SmartKitchenApp.Models;

namespace SmartKitchenApp.Services;

public sealed class SmartKitchenApiClient
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web);

    public SmartKitchenApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _jsonOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
    }

    public bool IsAuthenticated => !string.IsNullOrWhiteSpace(SecureStorage.Default.GetAsync("smartkitchen_token").GetAwaiter().GetResult());

    public async Task LoginAsync(string username, string password, CancellationToken cancellationToken = default)
    {
        await AuthenticateAsync("api/Auth/login", new AuthRequest(username, password), cancellationToken);
    }

    public async Task RegisterAsync(string username, string password, string email, CancellationToken cancellationToken = default)
    {
        await AuthenticateAsync("api/Auth/register", new RegisterRequest(username, password, email), cancellationToken);
    }

    public async Task<IReadOnlyList<Grocery>> GetGroceriesAsync(CancellationToken cancellationToken = default)
    {
        return await SendAsync<List<Grocery>>(HttpMethod.Get, "api/Groceries", cancellationToken) ?? [];
    }

    public async Task<Grocery> AddManualGroceryAsync(ManualGroceryRequest request, CancellationToken cancellationToken = default)
    {
        return await SendAsync<Grocery>(HttpMethod.Post, "api/Groceries/Manuel", cancellationToken, request)
            ?? throw new InvalidOperationException("The API did not return the created grocery.");
    }

    public async Task<Grocery> UpdateGroceryAsync(int id, GroceryUpdateRequest request, CancellationToken cancellationToken = default)
    {
        return await SendAsync<Grocery>(HttpMethod.Put, $"api/Groceries/{id}", cancellationToken, request)
            ?? throw new InvalidOperationException("The API did not return the updated grocery.");
    }

    public async Task<Grocery> ScanAsync(ScanRequest request, CancellationToken cancellationToken = default)
    {
        return await SendAsync<Grocery>(HttpMethod.Post, "api/Groceries/scan", cancellationToken, request)
            ?? throw new InvalidOperationException("The API did not return the grocery.");
    }

    public async Task<IReadOnlyList<Recipe>> GetRecipesAsync(CancellationToken cancellationToken = default)
    {
        return await SendAsync<List<Recipe>>(HttpMethod.Get, "api/Recipes", cancellationToken) ?? [];
    }

    public async Task LogoutAsync()
    {
        SecureStorage.Default.Remove("smartkitchen_token");
        await Task.CompletedTask;
    }

    private async Task AuthenticateAsync<TRequest>(string route, TRequest request, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.PostAsJsonAsync(route, request, _jsonOptions, cancellationToken);
        await EnsureSuccessAsync(response);
        var result = await response.Content.ReadFromJsonAsync<AuthResponse>(_jsonOptions, cancellationToken)
            ?? throw new InvalidOperationException("The API returned an empty authentication response.");
        await SecureStorage.Default.SetAsync("smartkitchen_token", result.Token);
    }

    private async Task<T?> SendAsync<T>(HttpMethod method, string route, CancellationToken cancellationToken, object? body = null)
    {
        using var request = new HttpRequestMessage(method, route);
        var token = await SecureStorage.Default.GetAsync("smartkitchen_token");
        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
        if (body is not null)
        {
            request.Content = JsonContent.Create(body, options: _jsonOptions);
        }

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<T>(_jsonOptions, cancellationToken);
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var message = await response.Content.ReadAsStringAsync();
        throw new HttpRequestException(string.IsNullOrWhiteSpace(message)
            ? $"The API returned {(int)response.StatusCode} ({response.ReasonPhrase})."
            : message,
            null,
            response.StatusCode);
    }
}
