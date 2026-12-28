using System.Text.Json;
using System.Text.Json.Serialization;
using WildPoker.Constants;
using WildPoker.Models;

namespace WildPoker.Services;

public interface IScoreService
{
    // Best score first.
    IReadOnlyList<ScoreEntry> GetTopScores();

    // Saves the score of a game, replacing the one saved for the same game earlier.
    void SaveScore(ScoreEntry entry);
}

public class ScoreService : IScoreService
{
    private const string StorageKey = "top_scores";

    private readonly IPreferences _preferences;

    public ScoreService(IPreferences preferences)
    {
        _preferences = preferences;
    }

    public IReadOnlyList<ScoreEntry> GetTopScores()
    {
        var json = _preferences.Get(StorageKey, string.Empty);

        if (string.IsNullOrEmpty(json))
        {
            return [];
        }

        try
        {
            var scores = JsonSerializer.Deserialize(json, ScoreJsonContext.Default.ListScoreEntry) ?? [];

            // Version 0.2.0 saved no castles; it gave 1 point per castle, so the score was the number of castles.
            return [.. scores.Select(x => x.Castles == 0 ? x with { Castles = x.Score } : x)];
        }
        catch (JsonException)
        {
            // Damaged data must not stop the game; start with an empty list.
            return [];
        }
    }

    public void SaveScore(ScoreEntry entry)
    {
        // With the same score, the older one stays higher.
        List<ScoreEntry> scores = [.. GetTopScores()
            .Where(x => x.GameId != entry.GameId)
            .Append(entry)
            .OrderByDescending(x => x.Score)
            .ThenBy(x => x.Date)
            .Take(AppConstants.top_scores_count)];

        _preferences.Set(StorageKey, JsonSerializer.Serialize(scores, ScoreJsonContext.Default.ListScoreEntry));
    }
}

[JsonSerializable(typeof(List<ScoreEntry>))]
internal partial class ScoreJsonContext : JsonSerializerContext;
