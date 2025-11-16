using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WildPoker.Constants;
using WildPoker.Models;
using WildPoker.Services;
using WildPoker.Views;

namespace WildPoker.ViewModels;

public partial class GamePageViewModel : ObservableObject
{
    private readonly IHandCalculationService _handCalculationService;

    public GamePageViewModel(IHandCalculationService handCalculationService)
    {
        _handCalculationService = handCalculationService;
    }

    public int Max_round => AppConstants.max_round;
    public int Max_card_change => AppConstants.max_change_cards_count;

    private int _attackBonus = 0;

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
    private int _enemyHealth;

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
    private bool _playerWin;

    public void InitializeGame(string name)
    {
        Player = new Player(name);

        InitNewGame(true);

        OnPropertyChanged();
    }

    private void FillHand()
    {

        for (int i = Player.Hand.Count; i < AppConstants.max_number_of_player_cards; i++)
        {
            Player.Hand.Add(Deck.Draw());
        }

        Player.SortCards();
    }

    [RelayCommand]
    private async Task PlayCards()
    {
        if (Player.SelectedCards.Count == 0)
        {
            return;
        }

        CalculateHand();

        if (EnemyHealth <= 0)
        {
            PlayerWin = true;
            return;
        }

        if (CurrentRound == AppConstants.max_round && EnemyHealth > 0)
        {
            PlayerLost = true;
            return;
        }

        RemoveSelectedCardsFromHand();

        FillHand();

        CurrentRound++;
        UpdatePlayButtonText();
    }

    [RelayCommand]
    private void ChangeCards()
    {
        if (Player.SelectedCards.Count == 0 || Card_change_count >= Max_card_change)
        {
            return;
        }

        Card_change_count++;
        UpdateChangeCardsButtonText();
        RemoveSelectedCardsFromHand();

        FillHand();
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
        SelectedCard = SelectedCard == card ? null : card;

        if (card.IsSelected)
        {
            card.IsSelected = !card.IsSelected;
            HighestCardRank = _handCalculationService.GetHandRank(Player.SelectedCards).ToString();
            return;
        }

        if (Player.SelectedCards.Count >= AppConstants.max_change_cards_at_once)
        {
            return;
        }

        card.IsSelected = !card.IsSelected;
        HighestCardRank = _handCalculationService.GetHandRank(Player.SelectedCards).ToString();
    }

    [RelayCommand]
    private void StartNewGame() => InitNewGame(true);

    [RelayCommand]
    private async Task NavigateToMainMenu() => await Shell.Current.Navigation.PopToRootAsync();

    [RelayCommand]
    private async Task NavigateToShopPage()
    {

        await Shell.Current.GoToAsync(nameof(ShopPage));

        InitNewGame(false);
    }


    private void CalculateHand()
    {
        var handPower = _handCalculationService.GetHandRank(Player.SelectedCards);

        EnemyHealth -= ((int)handPower + _attackBonus);
    }

    private void InitNewGame(bool reset)
    {
        CurrentRound = 1;
        _enemyCount = reset ? 1 : _enemyCount + 1;

        Card_change_count = 0;

        EnemyHealth = _enemyCount * AppConstants.enemy_health;
        EnemyName = $"Castle {_enemyCount}";
        HighestCardRank = "";

        if (reset)
        {
            _attackBonus = 0;
        }

        UpdateChangeCardsButtonText();
        UpdatePlayButtonText();

        Deck = new Deck();
        Deck.Shuffle();
        Player.Hand.Clear();
        SelectedCard = null;
        PlayerLost = false;
        PlayerWin = false;
        FillHand();
    }

    private void UpdatePlayButtonText() => PlayButtonText = $"Play\n {CurrentRound}/{Max_round}";
    private void UpdateChangeCardsButtonText() => ChangeCardsButtonText = $"Change\n   {Card_change_count}/{Max_card_change}";

    public void AddBonus(int bonus) => _attackBonus += bonus;
}
