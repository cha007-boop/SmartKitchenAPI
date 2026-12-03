namespace SmartKitchenApp;

public partial class AppShell : Shell
{
	public AppShell(LoginPage loginPage, MainPage mainPage)
	{
		InitializeComponent();
		Items.Add(new ShellContent
		{
			Route = "LoginPage",
			Content = loginPage,
			Title = "Sign in"
		});
		Items.Add(new ShellContent
		{
			Route = "MainPage",
			Content = mainPage,
			Title = "Kitchen"
		});
		CurrentItem = Items[0];
	}
}
