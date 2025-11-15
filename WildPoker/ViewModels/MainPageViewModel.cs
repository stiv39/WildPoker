using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WildPoker.Models;
using WildPoker.Constants;
using WildPoker.Views;

namespace WildPoker.ViewModels;

public partial class MainPageViewModel : ObservableObject
{
    [RelayCommand]
    private async Task NavigateToGamePage()
    {
        await NavigateAsync(nameof(GamePage));
    }

    [RelayCommand]
    private async Task NavigateToRulesPage()
    {;
        await NavigateAsync(nameof(GamePage));
    }

    private Task NavigateAsync(string pageName) => Shell.Current.GoToAsync(pageName);
    
}
