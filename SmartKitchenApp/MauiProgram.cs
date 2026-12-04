using Microsoft.Extensions.Logging;
using SmartKitchenApp.Services;
using ZXing.Net.Maui.Controls;

namespace SmartKitchenApp;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.UseBarcodeReader()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

#if ANDROID
		const string apiBaseAddress = "https://smartkitchenapi20261123093015-g3hmc6hgasf9esh2.italynorth-01.azurewebsites.net/";
#else
		const string apiBaseAddress = "https://smartkitchenapi20261123093015-g3hmc6hgasf9esh2.italynorth-01.azurewebsites.net/";
#endif

        builder.Services.AddSingleton(new HttpClient
		{
			BaseAddress = new Uri(apiBaseAddress)
		});
		builder.Services.AddSingleton<SmartKitchenApiClient>();
		builder.Services.AddTransient<LoginPage>();
		builder.Services.AddTransient<MainPage>();
		builder.Services.AddTransient<AddGroceryPage>();
		builder.Services.AddTransient<RecipesPage>();
		builder.Services.AddTransient<BarcodeScannerPage>();
		builder.Services.AddSingleton<AppShell>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
