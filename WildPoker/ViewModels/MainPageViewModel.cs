
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WildPoker.Models;

namespace WildPoker.ViewModels;

public partial class MainPageViewModel : ObservableObject
{
    private const int _max_number_of_player_cards = 5;
    private const int _enemy_health = 150;

    private int _enemyCount = 0;

    [ObservableProperty]
    private Player _player;

    [ObservableProperty]
    private Deck _deck;

    [ObservableProperty]
    private string _enemyName;

    [ObservableProperty]
    private int _enemyHealth;

    public void InitializeGame(string name)
    {
        EnemyHealth = _enemy_health;
        Player = new Player(name);
        Deck = new Deck();
        Deck.Shuffle();
        FillHand();

        _enemyCount++;
        EnemyHealth = _enemyCount * 150;
        EnemyName = $"Enemy {_enemyCount}";

        OnPropertyChanged();
    }

    private void FillHand()
    {

        for (int i = Player.Hand.Count; i < _max_number_of_player_cards; i++)
        {
            Player.Hand.Add(Deck.Draw());
        }
    }

    [RelayCommand]
    private void DrawCard()
    {
        if (Player.Hand.Count >= _max_number_of_player_cards)
        {
            return;
        }

        var card = Deck.Draw();
        Player.Hand.Add(card);
    }

    [RelayCommand]
    private void PlayCards()
    {
        var cardsToRemove = Player.Hand.Where(x => x.IsSelected).ToList();

        CalculateHand();

        foreach (var c in cardsToRemove)
        {
            Player.Hand.Remove(c);
        }

        FillHand();
    }

    [RelayCommand]
    private void ToggleCardSelection(Card card)
    {
        card.IsSelected = !card.IsSelected;
    }


    private void CalculateHand()
    {
        var handPower = Player.GetHandRank();

        EnemyHealth -= (int)handPower;

        if (EnemyHealth <= 0)
        {
            _enemyCount++;
            EnemyHealth = _enemyCount * 150;
            EnemyName = $"Enemy {_enemyCount}";

            Deck = new Deck();
            Deck.Shuffle();
            Player.Hand.Clear();
            FillHand();
        }
    }
}
