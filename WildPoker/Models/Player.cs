using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using WildPoker.Constants;

namespace WildPoker.Models;

public partial class Player : ObservableObject
{
    public string Name { get; }
    public ObservableCollection<Card> Hand { get; } = [];

    public ObservableCollection<Flag> Flags { get; } = [];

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

    public void AddFlag(Flag flag)
    {
        if (Flags.Count < AppConstants.max_number_of_flags)
        {
            Flags.Add(flag);
        }
    }

    public void RemoveFlag(Flag flag)
    {
        var flagExists = Flags.FirstOrDefault(x => x.Bonus == flag.Bonus);

        if (flagExists != null)
        {
            Flags.Remove(flagExists);
            OnPropertyChanged(nameof(Flags));
        }
    }
}
