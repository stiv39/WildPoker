using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WildPoker.Services;

namespace WildPoker.ViewModels;

public partial class MainPageViewModel : ObservableObject
{
    private readonly GamePageViewModel _gamePageViewModel;
    private readonly INavigationService _navigationService;

    public MainPageViewModel(GamePageViewModel gamePageViewModel, INavigationService navigationService)
    {
        _gamePageViewModel = gamePageViewModel;
        _navigationService = navigationService;
    }

    [RelayCommand]
    private async Task NavigateToGamePage(string? nickname)
    {
        // The game page is kept in memory, so start a new game every time Play is pressed.
        _gamePageViewModel.InitializeGame(nickname);

        await _navigationService.GoToAsync(AppPage.Game);
    }

    [RelayCommand]
    private async Task NavigateToRulesPage()
    {
        await _navigationService.GoToAsync(AppPage.Rules);
    }

    [RelayCommand]
    private async Task NavigateToScoresPage()
    {
        await _navigationService.GoToAsync(AppPage.Scores);
    }
}
