using CommunityToolkit.Mvvm.ComponentModel;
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

    public void LevelUp() => _level++;
}
