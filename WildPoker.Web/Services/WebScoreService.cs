using WildPoker.Models;
using WildPoker.Services;

namespace WildPoker.Web.Services;

// Saves scores in the browser and also sends them to the leaderboard.
public class WebScoreService(IScoreStorage storage, LeaderboardService leaderboard) : IScoreService
{
    private readonly ScoreService _scores = new(storage);

    public IReadOnlyList<ScoreEntry> GetTopScores() => _scores.GetTopScores();

    public void SaveScore(ScoreEntry entry)
    {
        _scores.SaveScore(entry);
        _ = leaderboard.SendAsync(entry);
    }
}
