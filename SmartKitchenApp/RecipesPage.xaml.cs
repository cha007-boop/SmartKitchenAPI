using SmartKitchenApp.Models;
using SmartKitchenApp.Services;

namespace SmartKitchenApp;

public partial class RecipesPage : ContentPage
{
    private readonly SmartKitchenApiClient _api;
    private readonly List<Recipe> _recipes = [];
    private readonly List<Grocery> _stock = [];
    private readonly List<string> _activeIngredients = [];
    private readonly List<string> _activeTypes = [];
    private readonly List<RecipeCard> _filteredCards = [];
    private const int PageSize = 10;
    private int _currentPage = 1;
    private string _selectedIngredient = string.Empty;
    private string _selectedType = string.Empty;

    public RecipesPage(SmartKitchenApiClient api)
    {
        InitializeComponent();
        _api = api;
        SortPicker.SelectedIndex = 0;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadRecipesAsync();
    }

    private async void OnRefreshClicked(object? sender, EventArgs e)
    {
        await LoadRecipesAsync();
    }

    private void OnFilterChanged(object? sender, EventArgs e)
    {
        ApplyFilters();
    }

    private void OnIngredientSearchChanged(object? sender, TextChangedEventArgs e)
    {
        _selectedIngredient = e.NewTextValue?.Trim() ?? string.Empty;
        var suggestions = _recipes
            .SelectMany(recipe => recipe.IngredientStrings)
            .Where(ingredient => !string.IsNullOrWhiteSpace(ingredient))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Where(ingredient => string.IsNullOrWhiteSpace(_selectedIngredient) || ingredient.Contains(_selectedIngredient, StringComparison.OrdinalIgnoreCase))
            .OrderBy(ingredient => ingredient)
            .Take(8)
            .ToList();

        IngredientSuggestionsView.ItemsSource = suggestions;
        IngredientSuggestionsView.IsVisible = suggestions.Count > 0 && !string.IsNullOrWhiteSpace(_selectedIngredient);
    }

    private void OnIngredientSuggestionSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is string ingredient)
        {
            _selectedIngredient = ingredient;
            IngredientSearchBar.Text = ingredient;
            IngredientSuggestionsView.SelectedItem = null;
            IngredientSuggestionsView.IsVisible = false;
        }
    }

    private void OnTypeSelected(object? sender, EventArgs e)
    {
        _selectedType = TypePicker.SelectedItem?.ToString() ?? string.Empty;
    }

    private void OnAddIngredientClicked(object? sender, EventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(_selectedIngredient) &&
            !_activeIngredients.Any(item => string.Equals(item, _selectedIngredient, StringComparison.OrdinalIgnoreCase)))
        {
            _activeIngredients.Add(_selectedIngredient);
        }

        IngredientSearchBar.Text = string.Empty;
        IngredientSuggestionsView.IsVisible = false;
        _selectedIngredient = string.Empty;
        ApplyFilters();
    }

    private void OnAddTypeClicked(object? sender, EventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(_selectedType) && !_activeTypes.Contains(_selectedType))
        {
            _activeTypes.Add(_selectedType);
        }

        TypePicker.SelectedItem = null;
        _selectedType = string.Empty;
        ApplyFilters();
    }

    private void OnClearFiltersClicked(object? sender, EventArgs e)
    {
        NameSearchBar.Text = string.Empty;
        _activeIngredients.Clear();
        _activeTypes.Clear();
        IngredientSearchBar.Text = string.Empty;
        TypePicker.SelectedItem = null;
        SortPicker.SelectedIndex = 0;
        ApplyFilters();
    }

    private async Task LoadRecipesAsync()
    {
        try
        {
            var recipes = await _api.GetRecipesAsync();
            var groceries = await _api.GetGroceriesAsync();

            _recipes.Clear();
            _recipes.AddRange(recipes);
            _stock.Clear();
            _stock.AddRange(groceries);

            TypePicker.ItemsSource = _recipes
                .Select(recipe => GetRecipeType(recipe))
                .Where(type => !string.IsNullOrWhiteSpace(type))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(type => type)
                .ToList();

            ApplyFilters();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Recipes", ex.Message, "OK");
        }
    }

    private void ApplyFilters()
    {
        var nameSearch = NameSearchBar?.Text?.Trim() ?? string.Empty;
        var stockedIngredients = _stock
            .Where(item => item.Quantity > 0)
            .Select(item => NormalizeIngredient(item.Ingredient ?? item.Name))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var filtered = _recipes
            .Where(recipe => recipe.Name.Contains(nameSearch, StringComparison.OrdinalIgnoreCase))
            .Where(recipe => _activeIngredients.All(filter => recipe.IngredientStrings.Any(ingredient =>
                NormalizeIngredient(ingredient).Contains(NormalizeIngredient(filter), StringComparison.OrdinalIgnoreCase))))
            .Where(recipe => _activeTypes.Count == 0 || _activeTypes.Contains(GetRecipeType(recipe)))
            .Select(recipe => CreateCard(recipe, stockedIngredients))
            .ToList();

        var sorted = SortPicker.SelectedIndex switch
        {
            1 => filtered.OrderBy(card => card.Name, StringComparer.CurrentCultureIgnoreCase).ToList(),
            2 => filtered.OrderByDescending(card => card.Name, StringComparer.CurrentCultureIgnoreCase).ToList(),
            _ => filtered.OrderBy(card => card.MissingCount).ThenBy(card => card.Name, StringComparer.CurrentCultureIgnoreCase).ToList()
        };

        _filteredCards.Clear();
        _filteredCards.AddRange(sorted);
        _currentPage = 1;
        DisplayCurrentPage();
        UpdateActiveFilters();
    }

    private void DisplayCurrentPage()
    {
        var pageCount = Math.Max(1, (int)Math.Ceiling(_filteredCards.Count / (double)PageSize));
        _currentPage = Math.Clamp(_currentPage, 1, pageCount);
        RecipesView.ItemsSource = _filteredCards.Skip((_currentPage - 1) * PageSize).Take(PageSize).ToList();
        ResultCountLabel.Text = $"{_filteredCards.Count} {(_filteredCards.Count == 1 ? "recipe" : "recipes")}";
        PageLabel.Text = $"Page {_currentPage} of {pageCount}";
        PreviousPageButton.IsEnabled = _currentPage > 1;
        NextPageButton.IsEnabled = _currentPage < pageCount;
    }

    private void OnPreviousPageClicked(object? sender, EventArgs e)
    {
        _currentPage--;
        DisplayCurrentPage();
    }

    private void OnNextPageClicked(object? sender, EventArgs e)
    {
        _currentPage++;
        DisplayCurrentPage();
    }

    private RecipeCard CreateCard(Recipe recipe, HashSet<string> stockedIngredients)
    {
        var ingredients = recipe.IngredientStrings.Where(item => !string.IsNullOrWhiteSpace(item)).ToList();
        var missingCount = ingredients.Count(ingredient => !stockedIngredients.Contains(NormalizeIngredient(ingredient)));
        return new RecipeCard
        {
            Name = recipe.Name,
            Type = GetRecipeType(recipe),
            IngredientSummary = ingredients.Count == 0 ? "No ingredients listed" : string.Join(" · ", ingredients),
            StockSummary = ingredients.Count == 0 ? string.Empty : missingCount == 0 ? "You have everything for this recipe" : $"{missingCount} missing ingredient{(missingCount == 1 ? "" : "s")}",
            MissingCount = missingCount
        };
    }

    private void UpdateActiveFilters()
    {
        ActiveFiltersLayout.Children.Clear();
        if (!string.IsNullOrWhiteSpace(NameSearchBar.Text))
        {
            AddFilterChip($"Name: {NameSearchBar.Text}", () =>
            {
                NameSearchBar.Text = string.Empty;
                ApplyFilters();
            });
        }

        foreach (var ingredient in _activeIngredients.ToList())
        {
            var filter = ingredient;
            AddFilterChip(filter, () =>
            {
                _activeIngredients.Remove(filter);
                ApplyFilters();
            });
        }

        foreach (var type in _activeTypes.ToList())
        {
            var filter = type;
            AddFilterChip(filter, () =>
            {
                _activeTypes.Remove(filter);
                ApplyFilters();
            });
        }
    }

    private void AddFilterChip(string text, Action remove)
    {
        var button = new Button
        {
            Text = $"{text} ×",
            TextColor = Colors.Black,
            BackgroundColor = Color.FromArgb("#F1F5EE"),
            BorderColor = Color.FromArgb("#DDE4DA"),
            BorderWidth = 1,
            CornerRadius = 18,
            Padding = new Thickness(10, 4),
            Margin = new Thickness(0, 0, 6, 6),
            FontSize = 11
        };
        button.Clicked += (_, _) => remove();
        ActiveFiltersLayout.Children.Add(button);
    }

    private static string GetRecipeType(Recipe recipe) =>
        string.IsNullOrWhiteSpace(recipe.Category) ? recipe.Area ?? "Recipe" : recipe.Category;

    private static string NormalizeIngredient(string ingredient)
    {
        var words = ingredient.Trim().ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return string.Join(' ', words.Select(word => word.EndsWith('s') && word.Length > 3 ? word[..^1] : word));
    }

    private sealed class RecipeCard
    {
        public string Name { get; init; } = string.Empty;
        public string Type { get; init; } = string.Empty;
        public string IngredientSummary { get; init; } = string.Empty;
        public string StockSummary { get; init; } = string.Empty;
        public int MissingCount { get; init; }
    }
}
