using Microsoft.Extensions.Logging;
using DotNet.Meteor.HotReload.Plugin;
using list_pokemons.Interfaces;
using list_pokemons.Services;
using list_pokemons.ViewModels;

namespace list_pokemons;

public static class MauiProgram
{

	private static void EnableServices(Microsoft.Maui.Hosting.MauiAppBuilder builder)
	{
		// Services can be registered here
		builder.Services.AddSingleton<IPokemonService, PokemonService>();
		builder.Services.AddTransient<PokemonViewModel>();
	}

	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			#if DEBUG
            .EnableHotReload()
			#endif
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		EnableServices(builder);

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
