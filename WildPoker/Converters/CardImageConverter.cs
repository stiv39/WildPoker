using System.Globalization;
using WildPoker.Models;

namespace WildPoker.Converters;

public class CardImageConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is Card card)
        {
            // Return the image resource path
            return $"{card.Suit.ToString().ToLower()}_{(int)card.Rank}.png";
        }
        return null;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return null; // Not needed in this case
    }
}
