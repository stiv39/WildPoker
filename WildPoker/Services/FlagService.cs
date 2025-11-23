using WildPoker.Models;
using WildPoker.Models.Enums;

namespace WildPoker.Services;

public interface IFlagService
{
    public List<Flag> GetFlags();
}

public class FlagService : IFlagService
{
    private readonly List<Flag> _flags = [
        new Flag("That hurts", "Increase attack damage", FlagBonus.AttackFlat, 10),
        new Flag("Big hands", "Increase number of cards", FlagBonus.IncreaseCards, 1),
        new Flag("Safe bet", "Increase number of turns", FlagBonus.IncreasePlay, 1),
        new Flag("Picky picker", "Increase number of changes", FlagBonus.IncreaseChanges, 1),
        new Flag("Red lover", "Increase attack damage of diamonds and hearths", FlagBonus.BuffRedCards, 5),
        new Flag("Always bet on black", "Increase attack damage of spades and clubs", FlagBonus.BuffBlackCards, 5),
        new Flag("First time always hurts", "Increase damage for first round", FlagBonus.FirstAttack, 100),
        new Flag("Save the best for last", "Increase damage for last round", FlagBonus.LastAttack, 100),
        ];

    public List<Flag> GetFlags()
    {
        Random random = new Random();
        return [.. _flags.OrderBy(x => random.Next()).Take(3)];
    }
}
