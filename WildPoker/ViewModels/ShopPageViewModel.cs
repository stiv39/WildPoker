using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WildPoker.Views;

namespace WildPoker.ViewModels;

public partial class ShopPageViewModel : ObservableObject
{
    private readonly GamePageViewModel _gamePageViewModel;

    public ShopPageViewModel(GamePageViewModel gamePageViewModel)
    {
        _gamePageViewModel = gamePageViewModel;
    }

    [RelayCommand]
    private async Task GoToNextGame() => await Shell.Current.GoToAsync(nameof(GamePage));

    [RelayCommand]
    private async Task AddBonus()
    {
        var toast = Toast.Make("BONUS ADDED!!", ToastDuration.Short);
        await toast.Show();
        _gamePageViewModel.AddBonus(10);
        await Shell.Current.GoToAsync(nameof(GamePage));
    }
}
