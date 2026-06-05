using PokeDex.MAUI.Views;

namespace PokeDex.MAUI;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("detail", typeof(DetailPage));
        Routing.RegisterRoute("settings", typeof(SettingsPage));
        Routing.RegisterRoute("profile", typeof(TrainerProfilePage));
    }

    private async void OnSettingsClicked(object? sender, EventArgs e)
    {
        if (CurrentState.Location.ToString().Contains("settings"))
        {
            return;
        }

        await GoToAsync("settings");
    }
}
