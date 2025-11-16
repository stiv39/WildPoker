using WildPoker.Models;
using WildPoker.Models.Enums;

namespace WildPoker.Services;

public interface IHandCalculationService
{
    HandRank GetHandRank(List<Card> hand);
    BonusResult CalculateFlagBonus(List<Flag> playerFlags);
}

public class HandCalculationService : IHandCalculationService
{
    public HandRank GetHandRank(List<Card> hand)
    {
        var count = hand.Count;

        if (count == 0)
        {
            return HandRank.None;
        }

        var sortedHand = hand.OrderBy(c => c.Rank).ToList();

        // Group cards by rank to identify pairs, three of a kind, etc.
        var rankGroups = hand.GroupBy(c => c.Rank).ToList();

        // Check for flush (all cards have the same suit)
        bool isFlush = count == 5 && hand.All(c => c.Suit == hand[0].Suit);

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

    public BonusResult CalculateFlagBonus(List<Flag> playerFlags)
    {
        var bonus = new BonusResult();

        foreach (var flag in playerFlags)
        {
            if (flag.Bonus == FlagBonus.IncreasePlay)
            {
                bonus.PlayIncrease = flag.CalculatedBonus;
                continue;
            }

            if (flag.Bonus == FlagBonus.IncreaseChanges)
            {
                bonus.ChangeIncrease = flag.CalculatedBonus;
                continue;
            }

            if (flag.Bonus == FlagBonus.IncreaseCards)
            {
                bonus.CardIncrease = flag.CalculatedBonus;
                continue;
            }

            if (flag.Bonus == FlagBonus.AttackFlat)
            {
                bonus.AttackIncrease = flag.CalculatedBonus;
                continue;
            }
        }

        return bonus;
    }
}

public class BonusResult
{
    public int CardIncrease { get; set; } = 0;
    public int PlayIncrease { get; set; } = 0;
    public int AttackIncrease { get; set; } = 0;
    public int ChangeIncrease { get; set; } = 0;

    public bool AnyBonusApplied => CardIncrease > 0 || PlayIncrease > 0 || ChangeIncrease > 0 || AttackIncrease > 0;

    public bool CardIncreaseBonusApplied => CardIncrease > 0;

    public bool PlayIncreaseBonusApplied => PlayIncrease > 0;

    public bool AttackIncreaseBonusApplied => AttackIncrease > 0;

    public bool ChangeIncreaseBonusApplied => ChangeIncrease > 0;
}
