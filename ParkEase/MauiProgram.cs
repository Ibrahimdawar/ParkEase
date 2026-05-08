using Microsoft.Extensions.Logging;
using ParkEase.Database;

namespace ParkEase
{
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

			// Register database
			builder.Services.AddSingleton<DatabaseService>();
			builder.Services.AddTransient<ParkEase.Pages.LoginPage>();
			builder.Services.AddTransient<ParkEase.Pages.DashboardPage>(); // 
			builder.Services.AddTransient<ParkEase.Pages.SlotsPage>(); //
			builder.Services.AddTransient<ParkEase.Pages.VehicleEntryPage>(); //
			builder.Services.AddTransient<ParkEase.Pages.VehicleExitPage>(); //
			builder.Services.AddTransient<ParkEase.Pages.FeeCalculatorPage>(); //
			builder.Services.AddTransient<ParkEase.Pages.HistoryPage>(); // 
#if DEBUG
			builder.Logging.AddDebug();
#endif

			return builder.Build();
		}
	}
}