using WildPoker.Models.Enums;

namespace WildPoker.Converters;

public class HandRankToNumberConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
    {
        if (value is string stringValue)
        {
            if (Enum.TryParse(typeof(HandRank), stringValue, true, out var handRank))
            {
                return handRank switch
                {
                    HandRank.None => (int)HandRank.None,
                    HandRank.HighCard => (int)HandRank.HighCard,
                    HandRank.Pair => (int)HandRank.Pair,
                    HandRank.TwoPair => (int)HandRank.TwoPair,
                    HandRank.ThreeOfKind => (int)HandRank.ThreeOfKind,
                    HandRank.Straight => (int)HandRank.Straight,
                    HandRank.Flush => (int)HandRank.Flush,
                    HandRank.FullHouse => (int)HandRank.FullHouse,
                    HandRank.FourOfKind => (int)HandRank.FourOfKind,
                    HandRank.StraightFlush => (int)HandRank.StraightFlush,
                    _ => 0
                };
            }
        }

        return 0;
    }

    public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        => throw new NotImplementedException();
}
