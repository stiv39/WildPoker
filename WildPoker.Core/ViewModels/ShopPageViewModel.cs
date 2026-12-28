using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using WildPoker.Constants;
using WildPoker.Models;
using WildPoker.Services;

namespace WildPoker.ViewModels;

public partial class ShopPageViewModel : ObservableObject
{
    private readonly GamePageViewModel _gamePageViewModel;
    private readonly IFlagService _flagService;
    private readonly IToastService _toastService;
    private readonly INavigationService _navigationService;

    [ObservableProperty]
    private ObservableCollection<Flag> _flags = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanAddSelectedFlag))]
    [NotifyPropertyChangedFor(nameof(IsFlagSlotNeeded))]
    [NotifyPropertyChangedFor(nameof(IsMaxLevelFlagOffered))]
    private Flag? _selectedFlag = null;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanAddSelectedFlag))]
    [NotifyPropertyChangedFor(nameof(IsFlagSlotNeeded))]
    [NotifyPropertyChangedFor(nameof(IsMaxLevelFlagOffered))]
    [NotifyPropertyChangedFor(nameof(FlagSlotsText))]
    private ObservableCollection<Flag> _playerFlags = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanAddSelectedFlag))]
    [NotifyPropertyChangedFor(nameof(IsFlagSlotNeeded))]
    [NotifyPropertyChangedFor(nameof(IsMaxLevelFlagOffered))]
    private bool _isExistingFlagSelected = false;

    [ObservableProperty]
    private bool _isContinueWarningVisible = false;

    private bool IsOfferedFlagSelected => SelectedFlag != null && !IsExistingFlagSelected;

    public bool CanAddSelectedFlag => IsOfferedFlagSelected && _gamePageViewModel.CanAddFlag(SelectedFlag!);

    // A new flag is selected, but the player has to delete one first.
    public bool IsFlagSlotNeeded => IsOfferedFlagSelected && !SelectedFlag!.IsMaxLevelOwned && !_gamePageViewModel.CanAddFlag(SelectedFlag!);

    // The player already has the selected flag at the highest level.
    public bool IsMaxLevelFlagOffered => IsOfferedFlagSelected && SelectedFlag!.IsMaxLevelOwned;

    // Shown when the player wants to leave the shop without a bonus.
    public string ContinueWarningText => IsOfferedFlagSelected
        ? $"You selected \"{SelectedFlag!.Name}\" but did not add it."
        : "You did not select any bonus.";

    public string FlagSlotsText => $"Your flags {PlayerFlags.Count}/{AppConstants.max_number_of_flags}";

    public string FlagSlotsFullText => $"All {AppConstants.max_number_of_flags} flag slots are full. Delete one of your flags to add this one.";

    public ShopPageViewModel(GamePageViewModel gamePageViewModel, IFlagService flagService, IToastService toastService, INavigationService navigationService)
    {
        _gamePageViewModel = gamePageViewModel;
        _flagService = flagService;
        _toastService = toastService;
        _navigationService = navigationService;

        Initialize();

        _playerFlags = [.. _gamePageViewModel.Player.Flags];
        OnPropertyChanged(nameof(PlayerFlags));
    }

    public void Initialize()
    {
        Flags.Clear();
        var flagsToAdd = _flagService.GetFlags();

        foreach (var flag in flagsToAdd)
        {
            Flags.Add(ToOffer(flag));
        }

        OnPropertyChanged(nameof(Flags));
    }

    // A flag the player already owns is offered at the level it would be upgraded to.
    private Flag ToOffer(Flag flag)
    {
        var owned = _gamePageViewModel.Player.Flags.FirstOrDefault(x => x.Name == flag.Name);

        if (owned == null)
        {
            return new Flag(flag.Name, flag.BonusText, flag.Bonus, flag.BonusValue);
        }

        var upgraded = new Flag(owned) { IsMaxLevelOwned = owned.IsMaxLevel };
        upgraded.LevelUp();
        return upgraded;
    }

    private void RefreshOffers()
    {
        for (int i = 0; i < Flags.Count; i++)
        {
            var isSelected = SelectedFlag == Flags[i];
            Flags[i] = ToOffer(Flags[i]);

            if (isSelected)
            {
                SelectedFlag = Flags[i];
            }
        }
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

    // Adding a bonus leaves the shop by itself, so this button always means leaving without one.
    [RelayCommand]
    private void AskToContinue()
    {
        OnPropertyChanged(nameof(ContinueWarningText));
        IsContinueWarningVisible = true;
    }

    [RelayCommand]
    private void StayInShop() => IsContinueWarningVisible = false;

    // Back arrow or back button: closes the warning if it is open, otherwise shows it.
    [RelayCommand]
    private void GoBack()
    {
        if (IsContinueWarningVisible)
        {
            StayInShop();
        }
        else
        {
            AskToContinue();
        }
    }

    [RelayCommand]
    private async Task GoToNextGame() => await _navigationService.GoBackAsync();

    [RelayCommand]
    private async Task AddBonus()
    {
        if (!CanAddSelectedFlag)
        {
            return;
        }

        _gamePageViewModel.AddBonus(SelectedFlag!);
        _toastService.Show("Bonus added!!");
        await _navigationService.GoBackAsync();
    }

    [RelayCommand]
    private void RemovePlayerFlag(Flag f)
    {
        _gamePageViewModel.RemovePlayerFlag(f);

        PlayerFlags = [.. _gamePageViewModel.Player.Flags];
        OnPropertyChanged(nameof(PlayerFlags));
        RefreshOffers();

        if (SelectedFlag != null && SelectedFlag.Equals(f))
        {
            SelectedFlag = null;
        }
    }
}
