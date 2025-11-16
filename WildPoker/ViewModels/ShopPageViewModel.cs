using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Core.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using WildPoker.Models;
using WildPoker.Services;
using WildPoker.Views;

namespace WildPoker.ViewModels;

public partial class ShopPageViewModel : ObservableObject
{
    private readonly GamePageViewModel _gamePageViewModel;
    private readonly IFlagService _flagService;

    [ObservableProperty]
    private ObservableCollection<Flag> _flags = [];

    [ObservableProperty]
    private Flag? _selectedFlag = null;

    public ShopPageViewModel(GamePageViewModel gamePageViewModel, IFlagService flagService)
    {
        _gamePageViewModel = gamePageViewModel;
        _flagService = flagService;

        Initialize();
    }

    public void Initialize()
    {
        Flags.Clear();
        var flagsToAdd = _flagService.GetFlags();

        foreach (var flag in flagsToAdd)
        {
            Flags.Add(flag);
        }

        OnPropertyChanged(nameof(Flags));
    }

    [RelayCommand]
    private void ToggleFlagSelection(Flag flag)
    {
        if (SelectedFlag == flag)
        {
            SelectedFlag = null;
            return;
        }

        SelectedFlag = flag;
    }

    [RelayCommand]
    private async Task GoToNextGame() => await Shell.Current.GoToAsync(nameof(GamePage));

    [RelayCommand]
    private async Task AddBonus()
    {
        var toast = Toast.Make("BONUS ADDED!!", ToastDuration.Short);
        await toast.Show();
        _gamePageViewModel.AddBonus(SelectedFlag);
        await Shell.Current.GoToAsync(nameof(GamePage));
    }
}
