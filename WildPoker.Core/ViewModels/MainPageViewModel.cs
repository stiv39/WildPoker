using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WildPoker.Models;
using WildPoker.Constants;
using WildPoker.Views;

namespace WildPoker.ViewModels;

public partial class MainPageViewModel : ObservableObject
{
    private readonly GamePageViewModel _gamePageViewModel;

    public MainPageViewModel(GamePageViewModel gamePageViewModel)
    {
        _gamePageViewModel = gamePageViewModel;
    }

    [RelayCommand]
    private async Task NavigateToGamePage()
    {
        // The game page is kept in memory, so start a new game every time Play is pressed.
        _gamePageViewModel.InitializeGame("Player");

        await NavigateAsync(nameof(GamePage));
    }

    [RelayCommand]
    private async Task NavigateToRulesPage()
    {
        await NavigateAsync(nameof(RulesPage));
    }

    [RelayCommand]
    private async Task NavigateToScoresPage()
    {
        await NavigateAsync(nameof(ScoresPage));
    }

    private Task NavigateAsync(string pageName) => Shell.Current.GoToAsync(pageName);
    
}
