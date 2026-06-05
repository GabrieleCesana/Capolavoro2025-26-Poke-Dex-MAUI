using PokeDex.MAUI.Models;

namespace PokeDex.MAUI.Converters;

public class TypeColorConverter : IValueConverter
{
    private static readonly Dictionary<string, Color> TypeColors = new(StringComparer.OrdinalIgnoreCase)
    {
        ["normal"] = Color.FromArgb("#A8A77A"),
        ["fire"] = Color.FromArgb("#EE8130"),
        ["water"] = Color.FromArgb("#6390F0"),
        ["electric"] = Color.FromArgb("#F7D02C"),
        ["grass"] = Color.FromArgb("#7AC74C"),
        ["ice"] = Color.FromArgb("#96D9D6"),
        ["fighting"] = Color.FromArgb("#C22E28"),
        ["poison"] = Color.FromArgb("#A33EA1"),
        ["ground"] = Color.FromArgb("#E2BF65"),
        ["flying"] = Color.FromArgb("#A98FF3"),
        ["psychic"] = Color.FromArgb("#F95587"),
        ["bug"] = Color.FromArgb("#A6B91A"),
        ["rock"] = Color.FromArgb("#B6A136"),
        ["ghost"] = Color.FromArgb("#735797"),
        ["dragon"] = Color.FromArgb("#6F35FC"),
        ["dark"] = Color.FromArgb("#705746"),
        ["steel"] = Color.FromArgb("#B7B7CE"),
        ["fairy"] = Color.FromArgb("#D685AD"),
    };

    public object Convert(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
    {
        if (value is string typeName && TypeColors.TryGetValue(typeName, out var color))
        {
            return color;
        }

        return Color.FromArgb("#A8A77A");
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
