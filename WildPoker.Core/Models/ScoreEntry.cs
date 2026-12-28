namespace WildPoker.Models;

// The result of one game. The id lets the entry grow while the game is still being played.
// The nickname is missing in the app and in scores saved by older versions.
public record ScoreEntry(Guid GameId, int Score, int Castles, DateTime Date, string? Nickname = null);
