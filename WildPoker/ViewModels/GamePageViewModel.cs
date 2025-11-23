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

    public int Max_round => AppConstants.max_round + _bonusResult.PlayIncrease;
    public int Max_card_change => AppConstants.max_change_cards_count + _bonusResult.ChangeIncrease;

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

    private BonusResult _bonusResult = new BonusResult();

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

        CalculateHandAndAttack();

        if (EnemyHealth <= 0)
        {
            PlayerWin = true;
            return;
        }

        if (CurrentRound == Max_round && EnemyHealth > 0)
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
            HighestCardRank = _handCalculationService.GetHandRank(Player.SelectedCards).HandRank.ToString();
            return;
        }

        if (Player.SelectedCards.Count >= AppConstants.max_change_cards_at_once)
        {
            return;
        }

        card.IsSelected = !card.IsSelected;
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
    private async Task NavigateToMainMenu() => await Shell.Current.Navigation.PopToRootAsync();

    [RelayCommand]
    private async Task NavigateToShopPage()
    {

        await Shell.Current.GoToAsync(nameof(ShopPage));

        InitNewGame(false);
    }


    private void CalculateHandAndAttack()
    {
        var result = _handCalculationService.GetHandRank(Player.SelectedCards);

        var blackCardBonus = Player.Flags.FirstOrDefault(x => x.Bonus == Models.Enums.FlagBonus.BuffBlackCards);
        var isBlackCardBonusActive = blackCardBonus != null;
        var numberOfBlackCards = isBlackCardBonusActive ? result.CountedCards.Where(x => x.IsBlack).Count() : 0;
        var blackCardsBonusCalculated = isBlackCardBonusActive ? blackCardBonus.CalculatedBonus * numberOfBlackCards : 0;


        var redCardBonus = Player.Flags.FirstOrDefault(x => x.Bonus == Models.Enums.FlagBonus.BuffRedCards);
        var isRedCardsBonusActive = redCardBonus != null;
        var numberOfRedCards = isRedCardsBonusActive ? result.CountedCards.Where(x => x.IsRed).Count() : 0;
        var redCardsBonusCalculated = isRedCardsBonusActive ? redCardBonus.CalculatedBonus * numberOfRedCards : 0;

        var firstRoundBonusDmg = CurrentRound == 1 ? _bonusResult.FirstAttackDmgIncreaseApplied ? _bonusResult.FirstAttackDmgIncrease : 0 : 0;
        var lastRoundBonusDmg = CurrentRound == Max_round ? _bonusResult.LastAttackDmgIncreaseApplied ? _bonusResult.LastAttackDmgIncrease : 0 : 0;

        var enemyHpCalculated = EnemyHealth - ((int)result.HandRank + result.CardDmg + _bonusResult.AttackIncrease + blackCardsBonusCalculated + redCardsBonusCalculated + firstRoundBonusDmg + lastRoundBonusDmg);

        EnemyHealth = enemyHpCalculated < 0 ? 0 : enemyHpCalculated;
        HighestCardRank = "";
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
            _bonusResult = new BonusResult();
            Player.Flags.Clear();
        }

        UpdateChangeCardsButtonText();
        UpdatePlayButtonText();

        Deck = new Deck();
        Deck.Shuffle();
        Player.Hand.Clear();
        SelectedCard = null;
        PlayerLost = false;
        PlayerWin = false;
        SelectedFlag = null;
        FillHand();
    }

    private void UpdatePlayButtonText() => PlayButtonText = $"Play\n {CurrentRound}/{Max_round}";
    private void UpdateChangeCardsButtonText() => ChangeCardsButtonText = $"Change\n   {Card_change_count}/{Max_card_change}";

    public void AddBonus(Flag flag)
    {
        var flagAlreadyThere = Player.Flags.FirstOrDefault(x => x.Name == flag.Name);
        if (flagAlreadyThere != null)
        {
            Player.Flags.Remove(flagAlreadyThere);
            flag.LevelUp();
        }

        Player.Flags.Add(flag);

        _bonusResult = _handCalculationService.CalculateFlagBonus([.. Player.Flags]);

        InitNewGame(false);
    }
}
