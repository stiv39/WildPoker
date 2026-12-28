using CommunityToolkit.Mvvm.ComponentModel;
using WildPoker.Services;

namespace WildPoker.ViewModels;

public record ScoreRow(int Position, int Score, int Castles, DateTime Date, string? Nickname);

public class ScoresPageViewModel : ObservableObject
{
    public IReadOnlyList<ScoreRow> Scores { get; }

    public bool HasScores => Scores.Count > 0;

    public bool HasNoScores => !HasScores;

    public ScoresPageViewModel(IScoreService scoreService)
    {
        Scores = [.. scoreService.GetTopScores().Select((x, i) => new ScoreRow(i + 1, x.Score, x.Castles, x.Date, x.Nickname))];
    }
}
