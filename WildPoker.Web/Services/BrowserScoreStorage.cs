using WildPoker.Services;

namespace WildPoker.Web.Services;

public class BrowserScoreStorage(GameScript script) : IScoreStorage
{
    public string Load() => script.LoadScores();

    public void Save(string scores) => script.SaveScores(scores);
}
