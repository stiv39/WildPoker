using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using WildPoker.Models;

namespace WildPoker.Web.Services;

public record LeaderboardEntry(string Nickname, int Score, int Castles, DateTime Date);

public record LeaderboardResult(Guid GameId, string Nickname, int Score, int Castles);

// Scores of all players, stored by the service in WildPoker.Leaderboard.
// Its address is LeaderboardUrl in wwwroot/appsettings.json; without it, the leaderboard is hidden.
public class LeaderboardService
{
    private static readonly TimeSpan[] RetryDelays = [TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(30)];

    private readonly HttpClient _client = new() { Timeout = TimeSpan.FromSeconds(15) };
    private readonly string? _scoresUrl;

    public LeaderboardService(IConfiguration configuration)
    {
        var url = configuration["LeaderboardUrl"];
        _scoresUrl = string.IsNullOrWhiteSpace(url) ? null : $"{url.TrimEnd('/')}/scores";
    }

    public bool IsAvailable => _scoresUrl != null;

    // Null when the leaderboard cannot be reached.
    public async Task<IReadOnlyList<LeaderboardEntry>?> GetTopScoresAsync()
    {
        try
        {
            return await _client.GetFromJsonAsync(_scoresUrl, LeaderboardJsonContext.Default.ListLeaderboardEntry);
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException or JsonException)
        {
            return null;
        }
    }

    // Runs in the background, so a slow or missing connection never holds up the game.
    public async Task SendAsync(ScoreEntry entry)
    {
        if (!IsAvailable || entry.Nickname == null)
        {
            return;
        }

        var result = new LeaderboardResult(entry.GameId, entry.Nickname, entry.Score, entry.Castles);

        for (int attempt = 0; !await TrySendAsync(result) && attempt < RetryDelays.Length; attempt++)
        {
            await Task.Delay(RetryDelays[attempt]);
        }
    }

    // False when it makes sense to try again.
    private async Task<bool> TrySendAsync(LeaderboardResult result)
    {
        try
        {
            using var response = await _client.PostAsJsonAsync(_scoresUrl, result, LeaderboardJsonContext.Default.LeaderboardResult);

            return (int)response.StatusCode is not (429 or >= 500);
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException)
        {
            return false;
        }
    }
}

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(List<LeaderboardEntry>))]
[JsonSerializable(typeof(LeaderboardResult))]
internal partial class LeaderboardJsonContext : JsonSerializerContext;
