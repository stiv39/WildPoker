namespace WildPoker.Services;

// Keeps the top scores as text between games.
public interface IScoreStorage
{
    // Empty when nothing is saved yet.
    string Load();

    void Save(string scores);
}
