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



			string databasePath = Path.Combine(FileSystem.AppDataDirectory, "furniture.db3");
		builder.Services.AddSingleton(new Database(databasePath));
		builder.Services.AddSingleton<IProductRepository, SqliteProductRepository>();
		builder.Services.AddSingleton<ICustomerRepository, SqliteCustomerRepository>();
		builder.Services.AddSingleton<IOrderRepository, SqliteOrderRepository>();
		builder.Services.AddSingleton<ProductsViewModel>();
		builder.Services.AddSingleton<ProductsPage>();
		builder.Services.AddSingleton<CustomersViewModel>();
		builder.Services.AddSingleton<CustomersPage>();
		builder.Services.AddSingleton<OrdersViewModel>();
		builder.Services.AddSingleton<OrdersPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
