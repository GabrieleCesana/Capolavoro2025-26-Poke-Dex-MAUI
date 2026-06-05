using Microsoft.Extensions.Logging;
using PokeDex.MAUI.Services;
using PokeDex.MAUI.ViewModels;
using PokeDex.MAUI.Views;

namespace PokeDex.MAUI;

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

        builder.Services.AddSingleton<HttpClient>();
        builder.Services.AddSingleton<IPokemonService, PokemonService>();
        builder.Services.AddSingleton<IDatabaseService, DatabaseService>();
        builder.Services.AddSingleton<IThemeService, ThemeService>();

        builder.Services.AddTransient<AppShell>();

        builder.Services.AddTransient<PokedexViewModel>();
        builder.Services.AddTransient<FavoritesViewModel>();
        builder.Services.AddTransient<DetailViewModel>();
        builder.Services.AddTransient<TeamViewModel>();
        builder.Services.AddTransient<SettingsViewModel>();
        builder.Services.AddTransient<TrainerProfileViewModel>();
        builder.Services.AddTransient<QuizViewModel>();

        builder.Services.AddTransient<PokedexPage>();
        builder.Services.AddTransient<FavoritesPage>();
        builder.Services.AddTransient<DetailPage>();
        builder.Services.AddTransient<TeamPage>();
        builder.Services.AddTransient<SettingsPage>();
        builder.Services.AddTransient<TrainerProfilePage>();
        builder.Services.AddTransient<QuizPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
