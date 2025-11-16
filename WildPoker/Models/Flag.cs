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

    public Flag(string name, string bonusText, FlagBonus bonus, int bonusValue)
    {
        Name = name;
        Bonus = bonus;
        BonusText = bonusText;
        BonusValue = bonusValue;
    }
}
