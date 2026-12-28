namespace WildPoker.Services;

public enum AppPage
{
    Menu,
    Game,
    Shop,
    Rules,
    Scores
}

public interface INavigationService
{
    Task GoToAsync(AppPage page);

    // Returns to the page from which the current one was opened.
    Task GoBackAsync();
}
