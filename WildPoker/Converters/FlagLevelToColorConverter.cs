using System.Globalization;
using WildPoker.Models;

namespace WildPoker.Converters;

public class FlagLevelToColorConverter : IValueConverter
{
    // Colours for level 1, 2, 3 and so on. All are dark enough for white text.
    private static readonly Color[] LevelColors =
    [
        Color.FromArgb("#3E8E4B"), // green
        Color.FromArgb("#2F6FC4"), // blue
        Color.FromArgb("#8A45C2"), // purple
        Color.FromArgb("#D9731A"), // orange
        Color.FromArgb("#C62F37"), // red
        Color.FromArgb("#1B9AA0"), // teal
        Color.FromArgb("#D1438F"), // pink
        Color.FromArgb("#B08A12"), // gold
        Color.FromArgb("#6B4A35"), // brown
        Color.FromArgb("#4A5568")  // slate
    ];

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var color = GetColor(value is Flag flag ? flag.Level : 1);

        return targetType == typeof(Brush) ? new SolidColorBrush(color) : color;
    }

    private static Color GetColor(int level)
    {
        if (level <= LevelColors.Length)
        {
            return LevelColors[Math.Max(level, 1) - 1];
        }

        // Higher levels get a generated colour; this step around the colour wheel keeps neighbours far apart.
        return Color.FromHsla(level * 0.381966 % 1, 0.65, 0.4);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return null; // Not needed in this case
    }
}
