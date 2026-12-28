namespace WildPoker.Models;

// The result of one game. The id lets the entry grow while the game is still being played.
public record ScoreEntry(Guid GameId, int Score, int Castles, DateTime Date);
