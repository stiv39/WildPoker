using WildPoker.Constants;
using WildPoker.Converters;
using WildPoker.Models;
using WildPoker.Models.Enums;

namespace WildPoker.Services;

public interface IHandCalculationService
{
    HandRankResult GetHandRank(List<Card> hand);

    BonusResult CalculateFlagBonus(List<Flag> playerFlags);

    public int CalculateHandDamage(List<Card> playerHand, List<Flag> playerFlags, int currentRound, int maxRound, int currentCardChange, int maxCardChange);
}

public class HandCalculationService : IHandCalculationService
{
    private readonly RankToNumberConverter _converter = new();

    private int CalculateCardsPower(List<Card> hand)
    {
        var calculatedRank = 0;

        foreach (var card in hand)
        {
            var value = _converter.Convert(card.Rank, null, null, null);
            calculatedRank = calculatedRank + (int)value;
        }

        return calculatedRank;
    }

    public HandRankResult GetHandRank(List<Card> hand) => CalculateHandRank(hand);


    public BonusResult CalculateFlagBonus(List<Flag> playerFlags) => CalculateHandBonus(playerFlags);

    private HandRankResult CalculateHandRank(List<Card> hand)
    {
        var count = hand.Count;

        if (count == 0)
        {
            return new HandRankResult(HandRank.None, 0, []);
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

        List<Card> handCards = new List<Card>(); // To store cards that are part of the hand rank

        if (isFlush && isStraight)
        {
            handCards = sortedHand; // All cards in a straight flush are part of the hand
            return new HandRankResult(HandRank.StraightFlush, CalculateCardsPower(handCards), handCards);
        }

        if (count > 3 && rankCount[0] == 4)
        {
            var fourOfAKindCards = rankGroups.First(g => g.Count() == 4).ToList();
            handCards.AddRange(fourOfAKindCards); // Add four of a kind cards
            return new HandRankResult(HandRank.FourOfKind, CalculateCardsPower(handCards), handCards);
        }

        if (count > 4 && rankCount[0] == 3 && rankCount[1] == 2)
        {
            var threeOfAKindCards = rankGroups.First(g => g.Count() == 3).ToList();
            var pairCards = rankGroups.First(g => g.Count() == 2).ToList();
            handCards.AddRange(threeOfAKindCards);
            handCards.AddRange(pairCards); // Add full house cards
            return new HandRankResult(HandRank.FullHouse, CalculateCardsPower(handCards), handCards);
        }

        if (isFlush)
        {
            handCards = sortedHand; // All cards are part of the flush
            return new HandRankResult(HandRank.Flush, CalculateCardsPower(handCards), handCards);
        }

        if (isStraight)
        {
            handCards = sortedHand; // All cards are part of the straight
            return new HandRankResult(HandRank.Straight, CalculateCardsPower(handCards), handCards);
        }

        if (count > 2 && rankCount[0] == 3)
        {
            var threeOfAKindCards = rankGroups.First(g => g.Count() == 3).ToList();
            handCards.AddRange(threeOfAKindCards); // Add three of a kind cards
            return new HandRankResult(HandRank.ThreeOfKind, CalculateCardsPower(handCards), handCards);
        }

        if (count > 3 && rankCount[0] == 2 && rankCount[1] == 2)
        {
            var pairCards1 = rankGroups.First(g => g.Count() == 2).ToList();
            var pairCards2 = rankGroups.Skip(1).First(g => g.Count() == 2).ToList();
            handCards.AddRange(pairCards1);
            handCards.AddRange(pairCards2); // Add two pair cards
            return new HandRankResult(HandRank.TwoPair, CalculateCardsPower(handCards), handCards);
        }

        if (count > 1 && rankCount[0] == 2)
        {
            var pairCards = rankGroups.First(g => g.Count() == 2).ToList();
            handCards.AddRange(pairCards); // Add pair cards
            return new HandRankResult(HandRank.Pair, CalculateCardsPower(handCards), handCards);
        }

        return new HandRankResult(HandRank.HighCard, CalculateCardsPower([sortedHand.Last()]), [sortedHand.Last()]);
    }

    private static BonusResult CalculateHandBonus(List<Flag> playerFlags)
    {
        var bonus = new BonusResult();

        foreach (var flag in playerFlags)
        {
            switch (flag.Bonus)
            {
                case FlagBonus.IncreasePlay: { bonus.PlayIncrease = flag.CalculatedBonus; break; }
                case FlagBonus.IncreaseChanges: { bonus.ChangeIncrease = flag.CalculatedBonus; break; }
                case FlagBonus.IncreaseCards: { bonus.CardIncrease = flag.CalculatedBonus;  break; }
                case FlagBonus.AttackFlat: { bonus.AttackIncrease = flag.CalculatedBonus; break; }
                case FlagBonus.FirstAttack: { bonus.FirstAttackDmgIncrease = flag.CalculatedBonus; break; }
                case FlagBonus.LastAttack: { bonus.LastAttackDmgIncrease = flag.CalculatedBonus; break; }
                case FlagBonus.BuffRedCards: { bonus.RedCardsDmgIncrease = flag.CalculatedBonus; break; }
                case FlagBonus.BuffBlackCards: { bonus.BlackCardsDmgIncrease = flag.CalculatedBonus; break; }

                case FlagBonus.NotUsedAllFlagsSpaces: { bonus.NotUsedAllFlagsSpacesDmgIncrease = flag.CalculatedBonus; break; }
                case FlagBonus.NotUsedAttacksBonus: { bonus.NotUsedAllAttacksDmgIncrese = flag.CalculatedBonus; break; }
                case FlagBonus.NotUsedCardChangeBonus: { bonus.NotUsedChangesDmgIncrease = flag.CalculatedBonus; break; }
            }
        }

        return bonus;
    }

    public int CalculateHandDamage(List<Card> playerHand, List<Flag> playerFlags, int currentRound, int maxRound, int cardChanges, int maxCardChanges)
    {
        var hand = CalculateHandRank(playerHand);
        var bonus = CalculateHandBonus(playerFlags);

        
        var blackCardsBonusCalculated = bonus.BlackCardsDmgIncreaseApplied ? hand.CountedCards.Where(x => x.IsBlack).Count() * bonus.BlackCardsDmgIncrease : 0;
        var redCardsBonusCalculated = bonus.RedCardsDmgIncreaseApplied ? hand.CountedCards.Where(x => x.IsRed).Count() * bonus.RedCardsDmgIncrease : 0;

        var firstRoundBonusDmg = currentRound == 1 ? bonus.FirstAttackDmgIncreaseApplied ? bonus.FirstAttackDmgIncrease : 0 : 0;
        var lastRoundBonusDmg = currentRound == maxRound ? bonus.LastAttackDmgIncreaseApplied ? bonus.LastAttackDmgIncrease : 0 : 0;

        var notUsedAllFlagsDmg = bonus.IsNotUsedAllFlagsSpacesDmgIncreaseApplied ? playerFlags.Count < AppConstants.max_number_of_flags ? bonus.NotUsedAllFlagsSpacesDmgIncrease : 0 : 0;

        var notUsedAllCardChangesDmg = bonus.IsNotUsedChangesDmgIncreaseApplied ? maxCardChanges > cardChanges ? (maxCardChanges - cardChanges) * bonus.NotUsedChangesDmgIncrease : 0 : 0;

        var notUsedAttacksDmg = bonus.IsNotUsedAllAttacksDmgIncreaseApplied ? maxRound > currentRound ? (maxRound - currentRound) * bonus.NotUsedAllAttacksDmgIncrese : 0 : 0;

        var together = (int)hand.HandRank
            + hand.CardDmg
            + bonus.AttackIncrease
            + blackCardsBonusCalculated
            + redCardsBonusCalculated
            + firstRoundBonusDmg
            + lastRoundBonusDmg
            + notUsedAllFlagsDmg
            + notUsedAllCardChangesDmg
            + notUsedAttacksDmg;
        return together;
    }
}


public class HandRankResult
{
    public HandRank HandRank { get; }

    public int CardDmg { get; }

    public List<Card> CountedCards { get; } = [];

    public HandRankResult(HandRank rank, int dmg, List<Card> countedCards)
    {
        HandRank = rank;
        CardDmg = dmg;
        CountedCards = countedCards;
    }
}

public class BonusResult
{
    // number of cards in hand
    public int CardIncrease { get; set; } = 0;

    // number of turns
    public int PlayIncrease { get; set; } = 0;

    // flat attack dmg
    public int AttackIncrease { get; set; } = 0;

    // number of cards change
    public int ChangeIncrease { get; set; } = 0;

    // first round attack
    public int FirstAttackDmgIncrease { get; set; } = 0;

    // last round attack
    public int LastAttackDmgIncrease { get; set; } = 0;

    // red cards in attack
    public int RedCardsDmgIncrease { get; set; } = 0;

    // black cards in attack
    public int BlackCardsDmgIncrease { get; set; } = 0;

    public int NotUsedAllAttacksDmgIncrese { get; set; } = 0;
    public int NotUsedChangesDmgIncrease { get; set; } = 0;
    public int NotUsedAllFlagsSpacesDmgIncrease { get; set; } = 0;

    public bool AnyBonusApplied =>
        CardIncreaseBonusApplied ||
        PlayIncreaseBonusApplied ||
        ChangeIncreaseBonusApplied ||
        AttackIncreaseBonusApplied ||
        FirstAttackDmgIncreaseApplied ||
        LastAttackDmgIncreaseApplied ||
        RedCardsDmgIncreaseApplied ||
        BlackCardsDmgIncreaseApplied ||
        IsNotUsedAllFlagsSpacesDmgIncreaseApplied ||
        IsNotUsedAllAttacksDmgIncreaseApplied ||
        IsNotUsedChangesDmgIncreaseApplied;

    public bool CardIncreaseBonusApplied => CardIncrease > 0;

    public bool PlayIncreaseBonusApplied => PlayIncrease > 0;

    public bool AttackIncreaseBonusApplied => AttackIncrease > 0;

    public bool ChangeIncreaseBonusApplied => ChangeIncrease > 0;

    public bool FirstAttackDmgIncreaseApplied => FirstAttackDmgIncrease > 0;

    public bool LastAttackDmgIncreaseApplied => LastAttackDmgIncrease > 0;

    public bool RedCardsDmgIncreaseApplied => RedCardsDmgIncrease > 0;
    public bool BlackCardsDmgIncreaseApplied => BlackCardsDmgIncrease > 0;

    public bool IsNotUsedAllAttacksDmgIncreaseApplied => NotUsedAllAttacksDmgIncrese > 0;
    public bool IsNotUsedChangesDmgIncreaseApplied => NotUsedChangesDmgIncrease > 0;
    public bool IsNotUsedAllFlagsSpacesDmgIncreaseApplied => NotUsedAllFlagsSpacesDmgIncrease > 0;
}

