namespace WildPoker.Models;

public static class FlagColors
{
    // Colours for level 1, 2, 3 and so on. All are dark enough for white text.
    private static readonly string[] LevelColors =
    [
        "#3E8E4B", // green
        "#2F6FC4", // blue
        "#8A45C2", // purple
        "#D9731A", // orange
        "#C62F37"  // red
    ];

    public static string GetColor(int level) => LevelColors[Math.Clamp(level, 1, LevelColors.Length) - 1];
}
