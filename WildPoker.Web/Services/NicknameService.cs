using System.Text.RegularExpressions;

namespace WildPoker.Web.Services;

// The player's nickname. It is asked for before the first game and remembered in the browser.
public partial class NicknameService
{
    public const int MinLength = 3;
    public const int MaxLength = 16;

    private readonly GameScript _script;

    // Null until the player enters one.
    public string? Nickname { get; private set; }

    public NicknameService(GameScript script)
    {
        _script = script;

        var saved = Clean(script.LoadNickname());
        Nickname = IsValid(saved) ? saved : null;
    }

    public static bool IsValid(string nickname) =>
        Clean(nickname) is { Length: >= MinLength and <= MaxLength } cleaned && AllowedCharacters().IsMatch(cleaned);

    public void Save(string nickname)
    {
        if (!IsValid(nickname))
        {
            return;
        }

        Nickname = Clean(nickname);
        _script.SaveNickname(Nickname);
    }

    private static string Clean(string nickname) => Spaces().Replace(nickname, " ").Trim();

    [GeneratedRegex(@"\s+")]
    private static partial Regex Spaces();

    // Letters of any language, numbers, spaces, - and _
    [GeneratedRegex(@"^[\p{L}\p{M}\p{Nd} _-]+$")]
    private static partial Regex AllowedCharacters();
}
