using CommunityToolkit.Maui.Core.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using WildPoker.Models.Enums;

namespace WildPoker.Models;

public partial class Player : ObservableObject
{
    public string Name { get; }
    public ObservableCollection<Card> Hand { get; } = [];

    public List<Card> SelectedCards => [.. Hand.Where(x => x.IsSelected)];

    public int Chips { get; set; } = 1000;

    public Player(string name)
    {
        Name = name;
    }

    public void SortCards()
    {
        var sortedHand = Hand.OrderBy(c => c.Rank).ToList();

        Hand.Clear();

        foreach (var card in sortedHand) 
            {
            Hand.Add(card);
            }


    }

    public HandRank GetHandRank()
    {
        var selectedCards = Hand.Where(x => x.IsSelected).ToList();
        var count = selectedCards.Count;

        if (count == 0)
        {
            return HandRank.None;
        }

        var sortedHand = selectedCards.OrderBy(c => c.Rank).ToList();

        // Group cards by rank to identify pairs, three of a kind, etc.
        var rankGroups = selectedCards.GroupBy(c => c.Rank).ToList();

        // Check for flush (all cards have the same suit)
        bool isFlush = count == 5 && selectedCards.All(c => c.Suit == selectedCards[0].Suit);

        // Check for straight (5 consecutive ranks)
        bool isStraight = count == 5 && sortedHand.Zip(sortedHand.Skip(1), (a, b) => b.Rank - a.Rank).All(d => d == 1);

        // Check for combinations
        var rankCount = rankGroups.Select(g => g.Count()).OrderByDescending(c => c).ToList();

        if (isFlush && isStraight)
            return HandRank.StraightFlush;
        if (count > 3 && rankCount[0] == 4)
            return HandRank.FourOfKind;
        if (count > 4 && rankCount[0] == 3 && rankCount[1] == 2)
            return HandRank.FullHouse;
        if (isFlush)
            return HandRank.Flush;
        if (isStraight)
            return HandRank.Straight;
        if (count > 2 && rankCount[0] == 3)
            return HandRank.ThreeOfKind;
        if (count > 3 && rankCount[0] == 2 && rankCount[1] == 2)
            return HandRank.TwoPair;
        if (count > 1 && rankCount[0] == 2)
            return HandRank.Pair;

        return HandRank.HighCard;
    }
}
