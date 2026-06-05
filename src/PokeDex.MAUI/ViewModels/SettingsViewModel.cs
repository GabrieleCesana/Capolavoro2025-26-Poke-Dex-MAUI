using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PokeDex.MAUI.Services;

namespace PokeDex.MAUI.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly IThemeService themeService;

    [ObservableProperty]
    private bool isDarkMode;

    partial void OnIsDarkModeChanged(bool value)
    {
        if (value != themeService.IsDarkMode)
        {
            themeService.ToggleTheme();
        }
    }

    public SettingsViewModel(IThemeService themeService)
    {
        this.themeService = themeService;
        IsDarkMode = themeService.IsDarkMode;
    }

    [RelayCommand]
    private void ToggleTheme()
    {
        themeService.ToggleTheme();
        IsDarkMode = themeService.IsDarkMode;
    }

    [RelayCommand]
    private async Task OpenProfileAsync()
    {
        await Shell.Current.GoToAsync("profile");
    }
}
