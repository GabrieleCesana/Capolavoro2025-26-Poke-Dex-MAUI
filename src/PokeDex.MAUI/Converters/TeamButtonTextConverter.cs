using System.Globalization;

namespace PokeDex.MAUI.Converters;

public class TeamButtonTextConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isInTeam && isInTeam)
        {
            return "Remove from Team";
        }

        return "Add to Team";
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
