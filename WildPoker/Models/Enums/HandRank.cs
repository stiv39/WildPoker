namespace WildPoker.Models.Enums;

public enum HandRank
{
    None = 0,
    HighCard = 5,
    Pair = 10,
    TwoPair = 20,
    ThreeOfKind = 100,
    Straight = 125,
    Flush = 150,
    FullHouse = 200,
    FourOfKind = 300,
    StraightFlush = 400
}
