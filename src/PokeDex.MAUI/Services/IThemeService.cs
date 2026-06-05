namespace PokeDex.MAUI.Services;

public interface IThemeService
{
    bool IsDarkMode { get; }
    void ToggleTheme();
    void ApplySavedTheme();
    event Action ThemeChanged;
}
