using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using WildPoker.Constants;

namespace WildPoker.Models;

public partial class Player : ObservableObject
{
    // Null when the player was not asked for a nickname.
    public string? Name { get; }
    public ObservableCollection<Card> Hand { get; } = [];

    public ObservableCollection<Flag> Flags { get; } = [];

    public List<Card> SelectedCards => [.. Hand.Where(x => x.IsSelected)];

    public int Chips { get; set; } = 1000;

    public Player(string? name)
    {
        Name = name;
    }

    // Inserts the card in rank order, so cards already in the hand stay where they are on screen.
    public void AddCard(Card card)
    {
        int index = 0;

        while (index < Hand.Count && Hand[index].Rank <= card.Rank)
        {
            index++;
        }

        Hand.Insert(index, card);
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
