using AurumPalace.App.ViewModels;
using AurumPalace.App.Views;
using Microsoft.Extensions.Logging;

namespace AurumPalace.App;

/// <summary>
/// Punto de arranque: configura fuentes y registra pantallas y ViewModels
/// en el contenedor de inyección de dependencias.
/// </summary>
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

		// Pantallas y ViewModels
		builder.Services.AddTransient<InicioViewModel>();
		builder.Services.AddTransient<InicioPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
