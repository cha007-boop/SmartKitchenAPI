namespace SmartKitchenApp;

public partial class AppShell : Shell
{
	public AppShell(LoginPage loginPage, MainPage mainPage, AddGroceryPage addGroceryPage, RecipesPage recipesPage, BarcodeScannerPage barcodeScannerPage)
	{
		InitializeComponent();
		Items.Add(new ShellContent
		{
			Route = "LoginPage",
			Content = loginPage,
			Title = "Sign in"
		});

		var appTabs = new TabBar
		{
			Route = "AppTabs",
			Title = "SmartKitchen"
		};
		appTabs.Items.Add(new ShellContent
		{
			Route = "MainPage",
			Content = mainPage,
			Title = "Groceries"
		});
		appTabs.Items.Add(new ShellContent
		{
			Route = "AddGroceryPage",
			Content = addGroceryPage,
			Title = "Add grocery"
		});
		appTabs.Items.Add(new ShellContent
		{
			Route = "RecipesPage",
			Content = recipesPage,
			Title = "Recipes"
		});
		appTabs.Items.Add(new ShellContent
		{
			Route = "BarcodeScannerPage",
			Content = barcodeScannerPage,
			Title = "Scan"
		});
		Items.Add(appTabs);
		CurrentItem = Items[0];
	}
}
