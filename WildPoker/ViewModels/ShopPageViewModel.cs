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

    [ObservableProperty]
    private ObservableCollection<Flag> _playerFlags = [];

    [ObservableProperty]
    private bool _isExistingFlagSelected = false;

    public ShopPageViewModel(GamePageViewModel gamePageViewModel, IFlagService flagService)
    {
        _gamePageViewModel = gamePageViewModel;
        _flagService = flagService;

        Initialize();

        _playerFlags = gamePageViewModel.Player.Flags.ToObservableCollection();
        OnPropertyChanged(nameof(PlayerFlags));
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
        IsExistingFlagSelected = false;
        SelectedFlag = flag;
    }

    [RelayCommand]
    private void ToggleExistingFlagSelection(Flag flag)
    {
        if (SelectedFlag == flag)
        {
            SelectedFlag = null;
            return;
        }

        IsExistingFlagSelected = true;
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

    [RelayCommand]
    private void RemovePlayerFlag(Flag f)
    {
        _gamePageViewModel.RemovePlayerFlag(f);

        PlayerFlags = _gamePageViewModel.Player.Flags.ToObservableCollection();
        OnPropertyChanged(nameof(PlayerFlags));

        if (SelectedFlag != null && SelectedFlag.Equals(f))
        {
            SelectedFlag = null;
        }
    }
}
