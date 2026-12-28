using System.Globalization;
using WildPoker.Models;

namespace WildPoker.Converters;

public class FlagLevelToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var color = Color.FromArgb(FlagColors.GetColor(value is Flag flag ? flag.Level : 1));

        return targetType == typeof(Brush) ? new SolidColorBrush(color) : color;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return null; // Not needed in this case
    }
}
