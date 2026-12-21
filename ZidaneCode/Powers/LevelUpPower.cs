using MegaCrit.Sts2.Core.Entities.Powers;

namespace Zidane.ZidaneCode.Powers;

public class LevelUpPower : ZidanePower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;
}