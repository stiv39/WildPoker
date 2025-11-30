using System.Globalization;
using WildPoker.Models;

namespace WildPoker.Converters;

public class FlagLevelToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is Flag flag)
        {
            switch (flag.Level)
            {
                case 1: return Colors.Black;
                case 2: return Colors.DarkGreen;
                case 3: return Colors.DarkRed;
                case 4: return Colors.White;
                default:
                    return Colors.Black;
            }
        }
        return Colors.Black;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return null; // Not needed in this case
    }
}
