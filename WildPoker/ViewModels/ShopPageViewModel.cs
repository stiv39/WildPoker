using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WildPoker.Views;

namespace WildPoker.ViewModels;

public partial class ShopPageViewModel : ObservableObject
{
    [RelayCommand]
    private async Task GoToNextGame() => await Shell.Current.GoToAsync(nameof(GamePage));
}
