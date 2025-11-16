using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WildPoker.Models.Enums;

namespace WildPoker.Converters;

public class RankToNumberConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
    {
        if (value is Rank)
        {
            return value switch
            {
                Rank.Two => (int)Rank.Two,
                Rank.Three => (int)Rank.Three,
                Rank.Four => (int)Rank.Four,
                Rank.Five => (int)Rank.Five,
                Rank.Six => (int)Rank.Six,
                Rank.Seven => (int)Rank.Seven,
                Rank.Eight => (int)Rank.Eight,
                Rank.Nine => (int)Rank.Nine,
                Rank.Ten => (int)Rank.Ten,
                Rank.Jack => (int)Rank.Ten,
                Rank.Queen => (int)Rank.Ten,
                Rank.King => (int)Rank.Ten,
                Rank.Ace => 11,
                _ => 0
            };
        }

        return 0;
    }

    public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        => throw new NotImplementedException();
}
