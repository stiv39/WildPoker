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
}
