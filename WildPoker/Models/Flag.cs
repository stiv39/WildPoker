using CommunityToolkit.Mvvm.ComponentModel;
using WildPoker.Constants;
using WildPoker.Models.Enums;

namespace WildPoker.Models;

public partial class Flag : ObservableObject
{
    [ObservableProperty]
    private string _name;

    [ObservableProperty]
    private string _bonusText;

    [ObservableProperty]
    private bool _isSelected;

    public FlagBonus Bonus { get; }

    public int BonusValue { get; }

    public int CalculatedBonus => BonusValue * Level;

    private int _level { get; set; } = 1;
    public int Level { get => _level; }

    public bool IsMaxLevel => Level >= AppConstants.max_flag_level;

    // Offered in the shop, but the player already has it at the highest level.
    public bool IsMaxLevelOwned { get; init; }

    public string LevelText => IsMaxLevel ? $"Level {Level} (max)" : $"Level {Level}";

    public Flag(string name, string bonusText, FlagBonus bonus, int bonusValue)
    {
        Name = name;
        Bonus = bonus;
        BonusText = bonusText;
        BonusValue = bonusValue;
    }

    public Flag(Flag flag)
    {
        Name = flag.Name;
        Bonus = flag.Bonus;
        BonusText = flag.BonusText;
        BonusValue = flag.BonusValue;
        _level = flag.Level;
    }

    public void LevelUp()
    {
        if (!IsMaxLevel)
        {
            _level++;
        }
    }
}
