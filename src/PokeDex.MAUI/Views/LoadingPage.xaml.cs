using PokeDex.MAUI.Services;

namespace PokeDex.MAUI.Views;

public partial class LoadingPage : ContentPage
{
    public LoadingPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await Task.Delay(2000);

        var themeService = IPlatformApplication.Current!.Services.GetRequiredService<IThemeService>();
        themeService.ApplySavedTheme();

        var shell = IPlatformApplication.Current!.Services.GetRequiredService<AppShell>();
        Application.Current!.Windows[0].Page = shell;
    }
}
