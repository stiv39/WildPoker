using CommunityToolkit.Maui.Core.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Diagnostics;
using WildPoker.Constants;
using WildPoker.Models;
using WildPoker.Services;
using WildPoker.Views;

namespace WildPoker.ViewModels;

public partial class GamePageViewModel : ObservableObject
{
    private const int CountdownStepMs = 40;
    private const int MaxCountdownMs = 1500;
    private const int CountdownFrameMs = 10;

    private readonly IHandCalculationService _handCalculationService;

    public GamePageViewModel(IHandCalculationService handCalculationService)
    {
        _handCalculationService = handCalculationService;
    }

    public int Max_round => AppConstants.max_round + _bonusResult.PlayIncrease;
    public int Max_card_change => AppConstants.max_change_cards_count + _bonusResult.ChangeIncrease;

    public bool CanChangeCards => Card_change_count < Max_card_change && Deck is { IsEmpty: false };

    public int CardsLeft => Deck?.CardsLeft ?? 0;

    // Shows the cards that are still in the pack.
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PackRows))]
    private bool _isPackVisible;

    // One row for each suit, sorted by rank so the order of drawing stays secret.
    public IReadOnlyList<IReadOnlyList<Card>> PackRows => IsPackVisible
        ? [.. Deck.GetDeckCards.GroupBy(x => x.Suit).OrderBy(x => x.Key).Select(x => x.OrderBy(card => card.Rank).ToList())]
        : [];

    [ObservableProperty]
    private int _card_change_count;

    private int _enemyCount = 0;

    [ObservableProperty]
    private Player _player;

    [ObservableProperty]
    private Deck _deck;

    [ObservableProperty]
    private string _enemyName;

    [ObservableProperty]
    private int _enemyLevel;

    [ObservableProperty]
    private string _enemyImage;

    [ObservableProperty]
    private int _enemyHealth;

    // What the player sees. Counts down to EnemyHealth after a hit.
    [ObservableProperty]
    private int _displayedEnemyHealth;

    [ObservableProperty]
    private int _currentRound;

    [ObservableProperty]
    private string _highestCardRank;

    [ObservableProperty]
    private string _playButtonText;

    [ObservableProperty]
    private string _changeCardsButtonText;

    [ObservableProperty]
    private Card? _selectedCard;

    [ObservableProperty]
    private bool _playerLost;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsWinMessageVisible))]
    private bool _playerWin;

    // Asks before going to the menu, because that ends the run.
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsWinMessageVisible))]
    private bool _isLeaveWarningVisible;

    public bool IsWinMessageVisible => PlayerWin && !IsLeaveWarningVisible;

    // The battle can be lost while the warning is open; then there is no progress left to warn about.
    partial void OnPlayerLostChanged(bool value)
    {
        if (value)
        {
            IsLeaveWarningVisible = false;
            IsPackVisible = false;
        }
    }

    partial void OnPlayerWinChanged(bool value)
    {
        if (value)
        {
            IsPackVisible = false;
        }
    }

    private BonusResult _bonusResult = new BonusResult();

    // Set by the game page. Shows the cards adding up the given damage and striking the castle.
    public Func<IReadOnlyList<Card>, int, Task>? AnimateAttack { get; set; }

    // Set by the game page. Shows changed cards leaving the hand.
    public Func<IReadOnlyList<Card>, Task>? AnimateCardsLeaving { get; set; }

    // Set by the game page. Shows the castle being hit.
    public Func<Task>? AnimateCastleHit { get; set; }

    // Set by the game page. Shows the defeated castle falling apart.
    public Func<Task>? AnimateCastleCollapse { get; set; }

    // Blocks input while an animation is running.
    private bool _isAnimating;

    public void InitializeGame(string name)
    {
        Player = new Player(name);

        InitNewGame(true);

        OnPropertyChanged();
    }

    private void FillHand()
    {
        int maxNumberOfCardsInHand = AppConstants.max_number_of_player_cards + _bonusResult.CardIncrease;

        for (int i = Player.Hand.Count; i < maxNumberOfCardsInHand; i++)
        {
            var card = Deck.Draw();

            if (card == null)
            {
                break;
            }

            Player.AddCard(card);
        }

        OnPropertyChanged(nameof(CardsLeft));
        OnPropertyChanged(nameof(PackRows));
        OnPropertyChanged(nameof(CanChangeCards));
        ChangeCardsCommand.NotifyCanExecuteChanged();
    }

    [RelayCommand]
    private async Task PlayCards()
    {
        if (_isAnimating || Player.SelectedCards.Count == 0)
        {
            return;
        }

        int damage = CalculateDamage();
        SelectedCard = null;

        if (!await RunAnimation(() => AnimateAttack?.Invoke(Player.SelectedCards, damage) ?? Task.CompletedTask))
        {
            return;
        }

        EnemyHealth = Math.Max(0, EnemyHealth - damage);
        ClearSelectionInfo();
        RemoveSelectedCardsFromHand();

        if (!await RunAnimation(ShowHit))
        {
            return;
        }

        if (EnemyHealth <= 0)
        {
            if (await RunAnimation(() => AnimateCastleCollapse?.Invoke() ?? Task.CompletedTask))
            {
                PlayerWin = true;
            }

            return;
        }

        if (CurrentRound == Max_round && EnemyHealth > 0)
        {
            PlayerLost = true;
            return;
        }

        FillHand();

        // The deck is empty and every card has been played, so there is nothing left to attack with.
        if (Player.Hand.Count == 0)
        {
            PlayerLost = true;
            return;
        }

        CurrentRound++;
        UpdatePlayButtonText();
    }

    [RelayCommand(CanExecute = nameof(CanChangeCards))]
    private async Task ChangeCards()
    {
        if (_isAnimating || Player.SelectedCards.Count == 0 || !CanChangeCards)
        {
            return;
        }

        // Only swap as many cards as the deck can replace; the highest selected cards stay in the hand.
        foreach (var card in Player.SelectedCards.Skip(Deck.CardsLeft))
        {
            card.IsSelected = false;
        }

        if (!await RunAnimation(() => AnimateCardsLeaving?.Invoke(Player.SelectedCards) ?? Task.CompletedTask))
        {
            return;
        }

        Card_change_count++;
        UpdateChangeCardsButtonText();
        RemoveSelectedCardsFromHand();
        ClearSelectionInfo();

        FillHand();
    }

    // Returns false when a new battle started in the meantime, so the action must not continue.
    private async Task<bool> RunAnimation(Func<Task> animation)
    {
        var deck = Deck;
        _isAnimating = true;

        try
        {
            await animation();
        }
        finally
        {
            _isAnimating = false;
        }

        return Deck == deck;
    }

    private async Task ShowHit()
    {
        if (AnimateCastleHit == null)
        {
            DisplayedEnemyHealth = EnemyHealth;
            return;
        }

        await Task.WhenAll(AnimateCastleHit(), CountDownHealth());
    }

    // Counts down one by one. Big hits count faster, so the player never waits longer than the maximum.
    private async Task CountDownHealth()
    {
        var deck = Deck;
        int start = DisplayedEnemyHealth;
        int damage = start - EnemyHealth;
        double duration = Math.Min(damage * CountdownStepMs, MaxCountdownMs);
        var stopwatch = Stopwatch.StartNew();

        while (DisplayedEnemyHealth > EnemyHealth)
        {
            await Task.Delay(CountdownFrameMs);

            if (Deck != deck)
            {
                return;
            }

            double progress = Math.Min(stopwatch.ElapsedMilliseconds / duration, 1);
            DisplayedEnemyHealth = start - (int)(damage * progress);
        }
    }

    // Clears the hand name and the card preview once the selected cards are gone.
    private void ClearSelectionInfo()
    {
        HighestCardRank = "";
        SelectedCard = null;
    }

    private void RemoveSelectedCardsFromHand()
    {
        if (Player.SelectedCards.Count == 0)
        {
            return;
        }

        foreach (var c in Player.SelectedCards)
        {
            Player.Hand.Remove(c);
        }
    }

    [RelayCommand]
    private void ToggleCardSelection(Card card)
    {
        if (_isAnimating)
        {
            return;
        }

        if (!card.IsSelected && Player.SelectedCards.Count >= AppConstants.max_change_cards_at_once)
        {
            return;
        }

        card.IsSelected = !card.IsSelected;

        // Preview the card just selected. After deselecting, only a card that is still selected may stay in the preview.
        if (card.IsSelected)
        {
            SelectedCard = card;
        }
        else if (SelectedCard is not { IsSelected: true })
        {
            SelectedCard = Player.SelectedCards.LastOrDefault();
        }

        HighestCardRank = _handCalculationService.GetHandRank(Player.SelectedCards).HandRank.ToString();
    }

    [ObservableProperty]
    private Flag? _selectedFlag;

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
    private void StartNewGame() => InitNewGame(true);

    [RelayCommand]
    private void AskToLeave() => IsLeaveWarningVisible = true;

    [RelayCommand]
    private void CancelLeave() => IsLeaveWarningVisible = false;

    [RelayCommand]
    private void ShowPack() => IsPackVisible = true;

    [RelayCommand]
    private void HidePack() => IsPackVisible = false;

    // Back arrow or back button: closes the pack or the warning if it is open, otherwise shows the warning.
    [RelayCommand]
    private async Task GoBack()
    {
        if (IsPackVisible)
        {
            HidePack();
            return;
        }

        if (PlayerLost)
        {
            await NavigateToMainMenu();
            return;
        }

        IsLeaveWarningVisible = !IsLeaveWarningVisible;
    }

    [RelayCommand]
    private async Task NavigateToMainMenu() => await Shell.Current.Navigation.PopToRootAsync();

    [RelayCommand]
    private async Task NavigateToShopPage()
    {

        await Shell.Current.GoToAsync(nameof(ShopPage));

        InitNewGame(false);
    }


    private int CalculateDamage() =>
        _handCalculationService.CalculateHandDamage(Player.SelectedCards, [.. Player.Flags], CurrentRound, Max_round, Card_change_count, Max_card_change);

    private void InitNewGame(bool reset)
    {
        _enemyCount = reset ? 1 : _enemyCount + 1;

        if (reset)
        {
            _bonusResult = new BonusResult();
            Player.Flags.Clear();
        }

        StartBattle();
    }

    // Deals a fresh battle against the current castle without moving on to the next one.
    private void StartBattle()
    {
        CurrentRound = 1;
        Card_change_count = 0;

        // 50, 150, 250, ...
        EnemyHealth = (2 * _enemyCount - 1) * AppConstants.enemy_health;
        DisplayedEnemyHealth = EnemyHealth;
        EnemyName = $"Castle {_enemyCount}";
        EnemyLevel = _enemyCount;
        EnemyImage = GetCastlePicture(_enemyCount);
        ClearSelectionInfo();

        UpdateChangeCardsButtonText();
        UpdatePlayButtonText();

        Deck = new Deck();
        Deck.Shuffle();
        Player.Hand.Clear();
        PlayerLost = false;
        PlayerWin = false;
        IsLeaveWarningVisible = false;
        IsPackVisible = false;
        SelectedFlag = null;
        FillHand();
    }

    // Stronger castles look different: castle_1.png for the first battles, then castle_2.png and so on up to the last one.
    private static string GetCastlePicture(int castleNumber)
    {
        int picture = (castleNumber - 1) / AppConstants.battles_per_castle_picture + 1;

        return $"castle_{Math.Min(picture, AppConstants.castle_pictures_count)}.png";
    }

    private void UpdatePlayButtonText() => PlayButtonText = $"Play\n {CurrentRound}/{Max_round}";
    private void UpdateChangeCardsButtonText() => ChangeCardsButtonText = $"Change\n   {Card_change_count}/{Max_card_change}";

    // A flag the player already owns is upgraded in place, so it never needs a free slot.
    public bool CanAddFlag(Flag flag) =>
        Player.Flags.Count < AppConstants.max_number_of_flags || Player.Flags.Any(x => x.Name == flag.Name);

    public void AddBonus(Flag flag)
    {
        var flagAlreadyThere = Player.Flags.FirstOrDefault(x => x.Name == flag.Name);
        if (flagAlreadyThere != null)
        {
            Player.Flags.Remove(flagAlreadyThere);
            var newFlag = new Flag(flagAlreadyThere);
            newFlag.LevelUp();

            Player.Flags.Add(newFlag);

            var flags = Player.Flags.ToList();

            Player.Flags.Clear();

            foreach(var f in flags)
            {
                Player.Flags.Add(f);
            }

            OnPropertyChanged(nameof(Player.Flags));
        }
        else
        {
            Player.AddFlag(flag);
        }



        RefreshBonus();

        StartBattle();
    }

    public void RemovePlayerFlag(Flag f)
    {
        Player.RemoveFlag(f);

        RefreshBonus();

        StartBattle();
    }

    private void RefreshBonus() => _bonusResult = _handCalculationService.CalculateFlagBonus([.. Player.Flags]);
}
