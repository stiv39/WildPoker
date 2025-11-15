using WildPoker.Models.Enums;

namespace WildPoker.Models;

public class Deck
{
    private List<Card> cards;
    private Random rng = new Random();

    public Deck()
    {
        cards = new List<Card>();
        foreach (CardSuit s in Enum.GetValues(typeof(CardSuit)))
            foreach (Rank r in Enum.GetValues(typeof(Rank)))
                cards.Add(new Card(s, r));
    }

    public void Shuffle()
    {
        cards = cards.OrderBy(c => rng.Next()).ToList();
    }

    public Card Draw()
    {
        var card = cards[0];
        cards.RemoveAt(0);
        return card;
    }

    public List<Card> GetDeckCards => cards;
}
