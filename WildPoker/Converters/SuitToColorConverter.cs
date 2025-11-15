using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WildPoker.Models.Enums;

namespace WildPoker.Converters;

public class SuitToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
    {
        if (value is CardSuit suit)
        {
            return suit switch
            {
                CardSuit.Hearts => Colors.Green,
                CardSuit.Diamonds => Colors.Red,
                CardSuit.Clubs => Colors.Blue,
                CardSuit.Spades => Colors.Black,
                _ => Colors.Gray
            };
        }
        return Colors.Gray;
    }

    public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        => throw new NotImplementedException();
}
