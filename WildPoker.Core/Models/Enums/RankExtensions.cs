namespace WildPoker.Models.Enums;

public static class RankExtensions
{
    // Attack power of a card.
    public static int GetPower(this Rank rank) => rank switch
    {
        Rank.Jack or Rank.Queen or Rank.King => 10,
        Rank.Ace => 11,
        _ => (int)rank
    };
}
