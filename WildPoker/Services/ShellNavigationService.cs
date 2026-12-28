using WildPoker.Views;

namespace WildPoker.Services;

public class ShellNavigationService : INavigationService
{
    public Task GoToAsync(AppPage page) => page switch
    {
        AppPage.Menu => Shell.Current.Navigation.PopToRootAsync(),
        AppPage.Game => Shell.Current.GoToAsync(nameof(GamePage)),
        AppPage.Shop => Shell.Current.GoToAsync(nameof(ShopPage)),
        AppPage.Rules => Shell.Current.GoToAsync(nameof(RulesPage)),
        AppPage.Scores => Shell.Current.GoToAsync(nameof(ScoresPage)),
        _ => throw new ArgumentOutOfRangeException(nameof(page))
    };

    public Task GoBackAsync() => Shell.Current.GoToAsync("..");
}
