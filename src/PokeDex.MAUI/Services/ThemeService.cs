namespace PokeDex.MAUI.Services;

public class ThemeService : IThemeService
{
    private const string ThemeKey = "app_theme";
    private const string DarkValue = "dark";
    private const string LightValue = "light";

    public bool IsDarkMode =>
        Application.Current?.UserAppTheme == AppTheme.Dark;

    public event Action? ThemeChanged;

    public void ApplySavedTheme()
    {
        var saved = Preferences.Get(ThemeKey, string.Empty);

        if (Application.Current is null)
        {
            return;
        }

        Application.Current.UserAppTheme = saved switch
        {
            DarkValue => AppTheme.Dark,
            LightValue => AppTheme.Light,
            _ => AppTheme.Dark
        };
    }

    public void ToggleTheme()
    {
        if (Application.Current is null)
        {
            return;
        }

        var newTheme = IsDarkMode ? AppTheme.Light : AppTheme.Dark;

        Application.Current.UserAppTheme = newTheme;

        Preferences.Set(ThemeKey, newTheme == AppTheme.Dark ? DarkValue : LightValue);

        ThemeChanged?.Invoke();
    }
}
