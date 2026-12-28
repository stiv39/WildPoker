using CommunityToolkit.Mvvm.ComponentModel;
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

    public string CardName => $"{Rank} of {Suit}";

    // Name of the picture without its extension.
    public string ImageName => $"{Suit.ToString().ToLowerInvariant()}_{(int)Rank}";

    public bool IsRed => Suit is CardSuit.Diamonds or CardSuit.Hearts;

    public bool IsBlack => Suit is CardSuit.Clubs or CardSuit.Spades;
}
