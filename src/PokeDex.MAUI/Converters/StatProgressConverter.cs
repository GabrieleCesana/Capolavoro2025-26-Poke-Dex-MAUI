using System.Globalization;

namespace PokeDex.MAUI.Converters;

public class StatProgressConverter : IValueConverter
{
    private const double MaxStat = 255.0;

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is int statValue)
        {
            return Math.Min(statValue / MaxStat, 1.0);
        }

        return 0.0;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
