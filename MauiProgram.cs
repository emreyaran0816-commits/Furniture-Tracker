using FurnitureTracker.Services;
using FurnitureTracker.ViewModels;
using FurnitureTracker.Views;
using Microsoft.Extensions.Logging;

namespace FurnitureTracker;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});



		builder.Services.AddSingleton<IProductRepository, InMemoryProductRepository>();
		builder.Services.AddSingleton<ProductsViewModel>();
		builder.Services.AddSingleton<ProductsPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
