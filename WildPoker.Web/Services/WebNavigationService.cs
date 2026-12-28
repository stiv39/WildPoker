using WildPoker.Services;

namespace WildPoker.Web.Services;

// Switches pages without changing the address, so the game runs from any folder of any web server.
public class WebNavigationService : INavigationService
{
    public AppPage CurrentPage { get; private set; } = AppPage.Menu;

    public event Action? PageChanged;

    // Set by the open page. Decides what the back arrow and the browser's back button do.
    public Func<Task>? BackPressed { get; set; }

    public Task GoToAsync(AppPage page)
    {
        BackPressed = null;
        CurrentPage = page;
        PageChanged?.Invoke();

        return Task.CompletedTask;
    }

    // The shop is the only page that is not opened from the menu.
    public Task GoBackAsync() => GoToAsync(CurrentPage == AppPage.Shop ? AppPage.Game : AppPage.Menu);

    public Task PressBackAsync() => BackPressed?.Invoke() ?? GoBackAsync();
}
