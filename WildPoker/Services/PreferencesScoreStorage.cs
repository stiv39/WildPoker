namespace WildPoker.Services;

public class PreferencesScoreStorage : IScoreStorage
{
    private const string StorageKey = "top_scores";

    private readonly IPreferences _preferences;

    public PreferencesScoreStorage(IPreferences preferences)
    {
        _preferences = preferences;
    }

    public string Load() => _preferences.Get(StorageKey, string.Empty);

    public void Save(string scores) => _preferences.Set(StorageKey, scores);
}
