using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WildPoker.Models.Enums;

namespace WildPoker.Models;

public partial class Card : ObservableObject
{
    public CardSuit Suit { get; }
    public Rank Rank { get; }

    [ObservableProperty]
    private bool _isSelected;

    public Card(CardSuit suit, Rank rank)
    {
        Suit = suit;
        Rank = rank;
    }

    public override string ToString() => $"{Rank} of {Suit}";

    public void Select() { IsSelected = !IsSelected; }

}
